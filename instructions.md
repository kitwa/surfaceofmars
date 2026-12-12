# Martian Robots - C#

## The challenge

The surface of Mars is modelled by a rectangular grid. Robots move around the grid based on instructions sent from Earth. Work out where each robot ends up.

A robot position consists of:

- An `(x, y)` coordinate
- An orientation: `N`, `S`, `E`, `W`

Instructions are a string of:

- `L` - turn left 90°
- `R` - turn right 90°
- `F` - move forward one grid point

The grid is bounded. If a robot moves off the grid, it is **LOST**. A lost robot leaves a *scent* at its last valid position, which stops any future robot from falling off at that same point.

### Input

An array of strings. The first element is the grid size (upper-right coordinates). Each robot then uses two entries: its starting position, then its instruction string.

```
[
  "5 3",
  "1 1 E",
  "RFRFRFRF",
  "3 2 N",
  "FRRFLLFFRRFLL",
  "0 3 W",
  "LLFFFLFLFL"
]
```

### Output

An array of strings - the final position and orientation of each robot, with `LOST` appended if it was lost.

```
[
  "1 1 E",
  "3 3 N LOST",
  "2 3 S"
]
```

### Constraints

- Maximum coordinate value: 50
- Instruction length: less than 100 characters

## What we give you

A deliberately bare starting point:

- A solution file and a single console project
- A `.gitignore` and `.editorconfig`
- This README
- The sample input and expected output above

That is all. There is no test project, no interfaces to fill in, and no hidden test suite waiting to go green. How the solution is structured, named and tested is yours to decide - that is a large part of what we are looking at.

## What we expect

### Your own project

Build it the way you would build something you had to maintain. Add the projects you think belong, split the code where you think it should split, and pick your own test framework.

We are not scoring you against a hidden shape. We are reading what you chose and why. That includes how you went about convincing yourself the thing actually works.

### Git history

Put the code in a public repository and commit as you go.

- Small, meaningful commits beat one big drop at the end
- Commit messages should say why, not just what
- Do not squash the history before sending it - we want to see the order you did things in

A repo with a single "initial commit" containing everything tells us nothing about how you work.

### How you used AI

We expect you to use AI, and we want to see how. This is not a trap, and there is no penalty for leaning on it heavily.

The session is screen recorded, so we can see how you work with it directly. There is nothing to write up afterwards.

What we are watching for is deliberateness: what you asked for, what you did with the answer, and the points where you decided not to take it. Reading an AI suggestion and rejecting it tells us more than a clean run. Thinking out loud as you go helps us follow you.

## Ground rules

- It should take about an hour. The window closes 24 hours after you start, so there is room to pick your moment - but we are not expecting a day's work, and a longer submission does not score better
- If you run out of time, send it anyway with a short note on what you would do next
- Tackle the hardest parts first
- Keep it simple
- No UI needed
- It should run without complicated setup - assume we have the .NET SDK and nothing else
- Use the sample data

## Getting started

```bash
dotnet build
dotnet run --project App
```

`dotnet test` is available if you want it.

## How we review it

We read the repository, the commit history and your tests, then we run it. In the follow-up conversation we will ask you to walk us through a decision or two - including one the AI made for you.