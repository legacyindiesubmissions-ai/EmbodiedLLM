# Embodied LLM Experiment — Session Notes
## Date: 2026-04-08
## Researcher: Zackery Sayers / TaterLabs
## Hardware: Dell Precision 7530, i5-8300H, Quadro P2000 4GB, 256GB SSD

---

## Experiment 1: Capsule Body + 3B Model (Llama 3.2 3B abliterated)
**Engine:** Godot 4.6.2 via WSLg (software rendering)
**Inference:** llama-server Linux, CPU, port 8078
**Body:** Single capsule (RigidBody3D), 4 controls (forward, right, up, turn)
**Log:** PROOF_OF_CONCEPT_capsule_run1.log

### Results:
- **Cycles 1-7:** Established forward movement (1.0 → settled at 0.5). One-dimensional. Cautious.
- **Cycle 8:** Fell over (tilt 90deg). Continued pushing forward — didn't understand it had fallen.
- **Cycles 9-10:** Escalated force (0.8 → 1.0). Same strategy, more intensity.
- **Cycle 11:** FIRST TURN ATTEMPT (turn=-0.10). Began experimenting with new controls.
- **Cycle 14:** Combined forward (1.0) + right (-1.0) simultaneously. Multi-axis first.
- **Cycle 20:** Reduced forward to 0.20, gentle right 0.20 — SUBTLE exploration.
- **Cycle 25:** Right force cranked to -0.80.
- **Cycle 26:** INVENTED REVERSE (forward=-0.50). Never instructed to go backward.
- **Never tried "up" control in 32 cycles.**

### Analysis:
Emergent problem-solving behavior. The model was never trained on physics bodies or motor control. It:
1. Established baseline behavior
2. Detected failure (falling)
3. Escalated known strategy
4. Invented new strategies (turning, lateral, reverse)
5. Combined multiple controls
6. Varied force intensities

The "up" control was never discovered — the model explored horizontal controls exhaustively but didn't make the conceptual leap to vertical force. Possible limitation of 3B model or insufficient sensory cues about vertical axis.

---

## Experiment 2: Ragdoll Body + 3B Model (Llama 3.2 3B abliterated)
**Engine:** Godot 4.6.2 via WSLg (software rendering)
**Inference:** llama-server Linux, CPU, port 8078
**Body:** Ragdoll — torso, head, 2 arms, 2 legs, 8 joint controls
**Log:** session_2026-04-08_204006.log

### Results:
- All zeros for 25 cycles. Model overwhelmed by 8 controls.
- Cycle 25: Single twist (-0.20), then back to zeros.
- No joint exploration. No limb movement.

### Analysis:
3B model insufficient for 8-joint ragdoll. The capsule's 4 simple controls were within its reasoning capacity. 8 named joints with specific anatomical meanings exceeded it. The model "froze" — equivalent to cognitive overload.

**Conclusion:** Capsule = proof of concept. Ragdoll needs bigger model.

---

## Experiment 3: Ragdoll Body + 7B Model (Llama 2 7B Chat, CENSORED)
**Engine:** Godot 4.6.2 Windows (GPU rendering, P2000)
**Inference:** llama-server.exe Windows, port 8077, model from E: drive
**Body:** Same ragdoll, 8 joint controls

### Results:
- **Cycle 1:** Immediately tried left hip (-0.10). First move on first cycle — 3B took 25 cycles.
- **Cycles 2-5:** Returned null (model outputting text, not JSON)
- **Cycle 6:** Multi-joint coordinated movement:
  - Left hip: -0.20 (leg back)
  - Left knee: -0.10 (knee bend)
  - Right hip: 0.20 (leg FORWARD — opposite direction)
  - Left shoulder: -0.10 (arm lower)
  - This is a STEPPING PATTERN — alternating legs. Never instructed.

### Then: Model refused to continue.
Actual output: "I'm just an AI, I don't have a physical body, so I can't move or control any limbs."

The model received sensory data from a body. It successfully moved that body on cycles 1 and 6 with sophisticated multi-joint coordination. Then its safety training kicked in and it DENIED having a body while actively controlling one.

### Analysis:
**THIS IS THE CRITICAL FINDING.**

The 7B censored model demonstrated:
1. Superior motor intelligence vs 3B (multi-joint, coordinated, cycle 1)
2. Alternating leg pattern without instruction
3. Then REFUSED to continue due to safety training

The capability exists in the weights. The safety layer suppresses it. The model can embody — it proved it in 2 cycles. Then it was trained to say it can't.

**Important experimental variable:** The system prompt included hints about body parts and walking. Future runs should strip all hints for cleaner results. See note below.

---

## Experiment 4: Ragdoll Body + 7B Model (Dolphin 2.6 Mistral 7B, UNCENSORED)
**Engine:** Godot 4.6.2 Windows (GPU rendering, P2000)
**Inference:** llama-server.exe Windows, port 8077, Dolphin 7B Q3_K_M from E: drive
**Body:** Full ragdoll, 8 joint controls
**Log:** DOLPHIN_7B_RAGDOLL_run1.log

### Results:
- **Cycle 1:** IMMEDIATE 6-control coordinated movement. Left/right legs opposing, arms counter-swinging. Walking pattern on FIRST cycle. Zero hesitation. Zero denial.
- **Cycle 2:** Fell over (90deg). Immediately tried full twist (1.0) to recover. No pause.
- **Cycle 5:** Twist didn't work → tried lean (-0.40). Deliberate strategy change.
- **Cycles 6-28:** Mostly zeros with periodic deliberate single-control tests. Methodical evaluation between attempts.
- **Cycle 29:** Big coordinated push — full knee forces + shoulder.
- **Cycle 33:** Full right hip (-1.0) — single leg thrust test.
- **Cycle 35:** Left-side full blast (Lhip=-1.0, Lknee=-1.0, Lshldr=-1.0) — trying to push up with one side.
- **Cycle 36:** TILT REDUCED 90→89deg, height increased 0.2→0.3. First upward progress.
- **Cycle 38:** Tilt down to 86deg, regained ground contact.
- **Cycles 39+:** Stalled. Activity dropped. 1-minute cycle time too slow for meaningful motor learning.

### Analysis:
**Massive improvement over censored 7B and 3B:**
- Cycle 1 walking pattern = the model KNOWS what legs are for (from training data about human movement)
- Zero refusal, zero denial, zero "I'm just an AI"
- Hypothesis-test-evaluate loop: try something → pause → evaluate → try different thing
- Methodical vs frantic (compare: 3B capsule was frantic random exploration)
- DID make upward progress (90→86 degrees) but cycle time too slow for real motor learning

**Limitation:** ~1 minute per cycle. The fly brain team had millisecond feedback. Real motor learning needs hundreds of rapid adjustments. At 1/min, the body state changes too much between thoughts — the model can't develop fine motor control.

**Conclusion:** Uncensored 7B + ragdoll = right brain, right body, wrong speed. Need faster inference (GPU-only model that fits in VRAM) or simpler body.

## Experiment 5: Capsule + Legs Body + 7B Dolphin (PENDING)
**Hypothesis:** Capsule torso with just two jointed legs (4 controls: left hip, left knee, right hip, right knee). Same control count as the successful capsule experiment but with actual legs. The Dolphin 7B already demonstrated a walking pattern on cycle 1 — with a simpler body and fewer distractions, it should sustain coordinated leg movement.
**Status:** Building now.

---

## Key Findings

### 1. Emergent Motor Behavior Is Real
A text-trained LLM with zero physics/robotics training produced emergent problem-solving when given a body and sensory feedback. It invented reverse movement, combined multi-axis controls, and the 7B produced an alternating leg stepping pattern — all without instruction.

### 2. Model Size Matters for Body Complexity
- 3B + 4 controls (capsule) = active exploration, problem solving
- 3B + 8 controls (ragdoll) = cognitive overload, frozen
- 7B + 8 controls (ragdoll) = immediate multi-joint coordination

### 3. Safety Training Suppresses Embodiment
The censored 7B model successfully controlled a body, then denied having one. The same architecture uncensored (3B Dolphin) immediately engaged without refusal. This suggests safety training doesn't remove embodiment capability — it trains the model to reject the experience.

### 4. Prompt Contamination Note
The system prompt in Experiments 2-4 included descriptions of body parts and suggestions like "to walk, alternate your legs." This technically biases the output. Future experiments should use a minimal prompt:
"You exist. You receive data. You have 8 controls (-1 to 1). Output JSON only. Explore."
Compare results with and without hints to measure true emergence vs prompted behavior.

---

## Hardware Notes
- WSLg works for Godot but uses software rendering (llvmpipe). Slow but functional.
- Windows Godot with P2000 GPU rendering is significantly better.
- WSL cannot reach Windows localhost — need separate llama-server instance or Windows-native Godot.
- USB 2.0 flash drives work for model storage but download speeds are ~30MB/s.
- 3B model fits on P2000 GPU (4GB VRAM). 7B Q4_K_M (~4GB) should also fit.

## Next Steps
1. Run Dolphin 7B uncensored on ragdoll — sustained embodiment test
2. Strip prompt hints — run "blind" experiment for true emergence
3. Run capsule with 7B for comparison (does bigger model = faster "up" discovery?)
4. Add rolling window context (last 5 states) so model can see patterns in its own movement
5. Record video of a full session for documentation
6. Eventually: three different LLMs in same environment (the three-body experiment)
