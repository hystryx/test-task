# Treasure Hunt

Mini-game where the player opens chests to find the winning one.

## Language

**Level**:
The part of the game where a round is played.
_Avoid_: Core, gameplay

**LevelData**:
The numbered setup of one round: its chests and attempts.
_Avoid_: Level (for the setup), stage

**Round**:
One play of a **LevelData**, from closed chests to a win or a loss.
_Avoid_: Match, game, session

**Opening**:
The time between choosing a chest and the chest being open; choosing another chest cancels it.
_Avoid_: Unlocking

**Attempt**:
The right to open one chest to the end; a cancelled **Opening** does not spend it.
_Avoid_: Try, move, life

**Meta**:
The part of the game outside a round.
_Avoid_: Menu, lobby

**Wallet**:
The player's balances, one per **Currency**.
_Avoid_: Bank, inventory

**Currency**:
A kind of value the player collects, such as Coins or Gems.
_Avoid_: Reward type, resource

**Reward**:
An amount of one **Currency** given to the player for winning a round: it is what the winning chest holds.
_Avoid_: Prize, loot
