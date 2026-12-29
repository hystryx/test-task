using System;
using System.Collections.Generic;
using TreasureHunt.Wallet;
using UnityEngine;

namespace TreasureHunt.Level
{
    public sealed class LevelDataException : Exception
    {
        public LevelDataException(int levelNumber, string field)
            : base($"Level {levelNumber}: invalid '{field}'")
        {
            LevelNumber = levelNumber;
            Field = field;
        }

        public int LevelNumber { get; }
        public string Field { get; }
    }

    /// <summary>
    /// Reads levels.json. Errors carry the level number, 0 when the file as a whole is wrong.
    /// </summary>
    internal sealed class LevelDataParser
    {
        public IReadOnlyList<LevelData> Parse(string json)
        {
            var file = Read(json);
            if (file?.levels == null || file.levels.Length == 0)
            {
                throw new LevelDataException(0, "levels");
            }

            var levels = new LevelData[file.levels.Length];
            for (var index = 0; index < levels.Length; index++)
            {
                levels[index] = ToLevel(file.levels[index], index + 1);
            }
            return levels;
        }

        private static FileDto Read(string json)
        {
            try
            {
                return JsonUtility.FromJson<FileDto>(json);
            }
            catch (ArgumentException)
            {
                throw new LevelDataException(0, "json");
            }
        }

        private static LevelData ToLevel(LevelDto level, int number)
        {
            if (level.chests <= 0)
            {
                throw new LevelDataException(number, "chests");
            }
            if (level.attempts <= 0)
            {
                throw new LevelDataException(number, "attempts");
            }
            if (level.chestRewards == null || level.chestRewards.Length == 0)
            {
                throw new LevelDataException(number, "chestRewards");
            }

            var rewards = new RewardDefinition[level.chestRewards.Length];
            for (var index = 0; index < rewards.Length; index++)
            {
                rewards[index] = ToReward(level.chestRewards[index], number);
            }
            return new LevelData(level.chests, level.attempts, rewards);
        }

        private static RewardDefinition ToReward(RewardDto reward, int number)
        {
            if (!Currency.TryFind(reward.currencyId, out var currency))
            {
                throw new LevelDataException(number, "currencyId");
            }
            if (reward.min <= 0)
            {
                throw new LevelDataException(number, "min");
            }
            if (reward.min > reward.max)
            {
                throw new LevelDataException(number, "max");
            }
            return new RewardDefinition(currency, reward.min, reward.max);
        }

        // Field names are the JSON keys.
        [Serializable]
        private sealed class FileDto
        {
            public LevelDto[] levels = null;
        }

        [Serializable]
        private sealed class LevelDto
        {
            public int chests = 0;
            public int attempts = 0;
            public RewardDto[] chestRewards = null;
        }

        [Serializable]
        private sealed class RewardDto
        {
            public string currencyId = null;
            public long min = 0;
            public long max = 0;
        }
    }
}
