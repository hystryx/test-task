# Treasure Hunt

Mini-game where the player opens chests to find the winning one.

## Language

**Level**:
The part of the game where a round is played.
_Avoid_: Core, gameplay

**LevelData**:
The numbered setup of one round: its chests, attempts and chest rewards.
_Avoid_: Level (for the setup), stage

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
An amount of one **Currency** given to the player for opening a chest or winning a round.
_Avoid_: Prize, loot
