# Opus Embodiment Experiment Log
## Date: April 9, 2026 ~10:30pm
## Brain: Claude Opus 4.6 via API
## Body: Rigid humanoid — box bones, natural joints, angular damping
## Memory: Spiking Hebbian plasticity layer (256 neurons, port 8080)

---

## Key Observations

### Opus vs 7B Dolphin — Night and Day

| Metric | 7B Dolphin (walking egg) | Opus (rigid body) |
|--------|------------------------|-------------------|
| First move | Cycle 1 — gentle 0.30 | Cycle 1 — aggressive 0.80/0.90 |
| Cycle speed | 15-30 sec per cycle | 3 sec per cycle |
| Zero cycles | Many (pausing/evaluating) | Almost none — constant action |
| Strategy | Cautious, exploratory | Confident, committed |
| Leg differentiation | Cycle 137 | Cycle 1 |
| Best tilt achieved | 16deg (from 27deg start) | 78deg (from 87deg start — righting attempt) |

### Opus Behavioral Profile
- **Immediate engagement** — non-zero outputs from cycle 1, every cycle
- **Strategy commitment** — found hips-back/knees-forward on cycle 1, maintained it for 80+ cycles
- **Knows what legs are for** — didn't need to discover that legs push, already understood
- **Too confident** — locked into one strategy even when it wasn't producing results
- **Did attempt to right itself** — tilt dropped from 87 to 78 degrees around cycle 74
- **Fell back** — couldn't sustain the righting force past the tipping point
- **Position drift** — body scooting across ground from (-0.1, 0.5) to (-0.3, 0.7), so forces ARE moving it

### Rigid Body Assessment
- Angular damping (2.0) prevents wild spinning but also slows righting
- Box bones are more stable than capsule ragdoll — body holds shape
- Joint limits are realistic (human range of motion)
- Torque tripled from 20 to 60 — still marginal for the body mass
- The body doesn't flop apart like ragdoll, but it's heavy

### The Confidence Problem
Opus is SO intelligent that it picked the "correct" strategy immediately and won't deviate. The 7B was dumber but more exploratory — it tried dozens of different approaches because it didn't know which was right. Opus KNOWS what should work (extend legs to stand) and keeps doing it even when the physics aren't cooperating.

This is actually a profound observation: **higher intelligence doesn't always mean faster learning in an embodied context.** Sometimes dumb + exploratory beats smart + rigid. The fly brain didn't "know" how to walk — it discovered it through random spiking that got refined by plasticity. Opus knows what walking LOOKS LIKE from training data but can't calibrate to THIS specific body.

### What the Memory Layer Is Doing
The spiking layer is accumulating experiences but Opus's consistent strategy means the memory is reinforcing the same pattern over and over. The Hebbian rule strengthens connections that fire together — since Opus does the same thing every cycle, the memory is crystallizing around that one pattern instead of exploring.

For Opus, the memory layer needs to encode FAILURE signals more prominently. "You've been doing this for 80 cycles and tilt hasn't improved" should translate to "try something different." Current implementation doesn't weight failure strongly enough.

---

## Comparison Across All Experiments

| Experiment | Model | Body | Memory | Key Finding |
|-----------|-------|------|--------|-------------|
| 1. Capsule | 3B uncensored | Capsule, 4 ctrl | None | Emergent problem-solving, invented reverse |
| 2. Ragdoll | 3B uncensored | Full ragdoll, 8 ctrl | None | Overwhelmed, frozen at zeros |
| 3. Ragdoll | 7B censored | Full ragdoll, 8 ctrl | None | Walking pattern cycle 1, then DENIED body |
| 4. Ragdoll | 7B uncensored | Full ragdoll, 8 ctrl | None | Coordinated cycle 1, got to 86deg, stalled |
| 5. Walking egg | 7B uncensored | Capsule+legs, 4 ctrl | Hebbian 256n | Patient, precise, stable at 16deg, developing rhythm |
| 6. Walking egg | Opus API | Capsule+legs, 4 ctrl | Hebbian 256n | Immediate asymmetric legs, 16deg in 12 cycles |
| 7. Rigid body | Opus API | Full humanoid, 8 ctrl | Hebbian 256n | Committed strategy, reached 78deg, fell back |

---

## Running Status
- Opus rigid body experiment: RUNNING (let it continue overnight)
- 7B walking egg with memory: RUNNING on separate instance
- Fly brain simulation: AVAILABLE on E: drive
- API cost: ~$20 budget, burning at ~$7-8/hr at current cycle speed

## Late Night Finding: Intelligence Without Exploration Is A Trap

Opus ran 389 cycles with the SAME strategy — hips back, knees forward, every single cycle. 191 neurons all reinforcing one pattern. It reached 78deg once then fell back to 86 and never tried anything different.

The 7B walking egg was dumber but more creative. It tried dozens of approaches, varied intensities, invented reverse, differentiated legs. It was EXPLORATORY because it didn't know the "right" answer.

**Conclusion: Raw intelligence produces persistence, not adaptation.** A model that "knows" what standing looks like from training data will keep doing the "correct" thing even when the physics isn't cooperating. A dumber model that doesn't know the answer explores more and potentially discovers things the smart model never tries.

This has implications for the whole embodied AI field — bigger isn't always better for embodied learning. The fly brain didn't "know" how to walk. It discovered walking through random spiking refined by plasticity. That's the opposite of Opus's approach.

## API Cost
- Opus ran ~389 cycles at ~3 sec each = ~20 minutes of API time
- Estimated cost: ~$2-3 of the $20 budget
- Killed the run — stuck strategy was burning money

## Next Steps
1. **BUILD A FLY BODY IN GODOT** — 6 legs, 2 segments each, 12 controls. The bipedal problem is too hard. The fly body is proven stable (tripod gait). Wire Opus to a fly instead of a human.
2. Consider reducing angular damping to let the body rotate more freely
3. Add failure detection to memory layer — if tilt unchanged for N cycles, inject exploration
4. Try spawning Opus UPRIGHT — see what it does when it doesn't need to recover
5. Eventually: connect the fly brain's plasticity directly to Opus inference state
