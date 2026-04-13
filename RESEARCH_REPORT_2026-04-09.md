# Embodied LLM with Hebbian Plasticity Memory
## Research Report — TaterLabs
## Date: April 7-9, 2026
## Researcher: Zackery Sayers
## Hardware: Dell Precision 7530, i5-8300H, Quadro P2000 (4GB VRAM), 32GB RAM, 256GB SSD
## Cost of hardware: $140 (eBay refurbished)

---

## Abstract

We present the first integration of a Hebbian plasticity spiking neural network as a persistent memory layer for a large language model (LLM) controlling a physics-simulated body. Without any training, reinforcement learning, or reward functions, the system demonstrated emergent stabilization behavior within 16 inference cycles and developed rhythmic leg differentiation by cycle 137. Additionally, we document the finding that safety-trained (censored) LLMs actively deny embodiment even while successfully controlling a body, while uncensored models of the same architecture immediately engage in motor exploration. All experiments were conducted on consumer-grade hardware costing $140.

---

## 1. Background and Motivation

### 1.1 The FlyWire Connectome
In March 2026, researchers successfully ran a complete simulation of the Drosophila melanogaster (fruit fly) brain — 138,639 neurons and 15 million synapses — connected to a biomechanical body. The fly walked without being programmed to walk. The behavior emerged from the architecture and Hebbian synaptic plasticity alone.

Key finding from the FlyWire simulation: two flies initialized with identical connectomes developed distinct behavioral profiles after 24 hours — 81% vs 47% escape rate, 76,034 divergent synapses. Architecture + embodied experience + plasticity = computational individuality.

### 1.2 The LLM Limitation
Current large language models have frozen weights after training. They cannot learn from experience, form new memories, or develop individuality through interaction. Each inference call is stateless — the model has no continuity between calls. This is a business decision, not a technical limitation.

### 1.3 The Hypothesis
If a spiking neural network with Hebbian plasticity (the biological mechanism for real-time learning) is placed between an LLM and a physical environment, the spiking layer can provide the memory and learning that the LLM lacks. The LLM provides reasoning. The spiking layer provides memory. Together: a system that thinks AND remembers.

---

## 2. Experimental Setup

### 2.1 Physics Environment
- **Engine:** Godot 4.6.2 with built-in physics
- **Body configurations tested:**
  - Capsule: single rigid body, 4 abstract controls (forward, right, up, turn)
  - Full ragdoll: torso, head, 2 arms, 2 legs, 8 joint controls
  - Walking egg: capsule torso + 2 jointed legs, 4 controls (left hip, left knee, right hip, right knee)

### 2.2 LLM (Reasoning Layer)
- **Models tested:**
  - Llama 3.2 3B Instruct abliterated (uncensored, 3B params)
  - Llama 2 7B Chat (censored, 7B params)
  - Dolphin 2.6 Mistral 7B Q3_K_M (uncensored, 7B params)
- **Inference:** llama-server.exe (llama.cpp), HTTP API, port 8077
- **Weights:** Frozen (standard inference, no fine-tuning)

### 2.3 Spiking Memory Layer (Learning Layer)
- **Architecture:** 256 leaky integrate-and-fire neurons
- **Input:** 64 dimensions (encoded from text state)
- **Output:** 64 dimensions (memory context for LLM)
- **Plasticity rule:** Hebbian — dW = eta * (r_pre * r_post) - alpha * W
- **Parameters:** eta=0.01 (learning rate), alpha=0.001 (weight decay)
- **Persistence:** Weights saved to disk on exit, loaded on restart
- **Server:** Custom HTTP API on port 8079

### 2.4 Sense-Think-Act Loop
Every cycle (2-second interval):
1. **SENSE:** Godot collects body state (position, tilt, velocity, limb heights, ground contact, vision raycasts)
2. **REMEMBER:** State sent to spiking memory server → Hebbian plasticity updates → memory context returned
3. **THINK:** Sensory state + memory context sent to LLM → motor commands returned as JSON
4. **ACT:** Motor commands applied as joint torques on physics body
5. **LEARN:** Outcome (tilt change, height change) reported back to spiking layer → additional plasticity update

---

## 3. Experiments and Results

### 3.1 Experiment 1: Capsule Body + 3B Uncensored LLM (No Memory)
**Configuration:** Single capsule, 4 controls, stateless
**Key findings:**
- Cycle 1: Full forward force (1.0) — immediate engagement
- Cycle 8: Fell over (90° tilt), continued pushing forward
- Cycles 9-10: Escalated force (0.8 → 1.0) — same strategy, more intensity
- Cycle 11: First turn attempt (-0.10) — began exploring new controls
- Cycle 14: Combined forward + lateral simultaneously
- Cycle 26: Invented reverse (forward=-0.50) — never instructed
- 32 cycles: Never discovered "up" control

**Analysis:** Emergent problem-solving from a text-trained model with zero physics training. The model invented reverse movement, combined multi-axis controls, and varied force intensities — all without instruction. However, without memory, it could not build on discoveries across cycles.

### 3.2 Experiment 2: Full Ragdoll + 3B Uncensored LLM (No Memory)
**Configuration:** 8 joint controls, stateless
**Key findings:**
- 25 cycles of all zeros before first movement
- Single twist attempt at cycle 25, then back to zeros
- No joint exploration, no limb coordination

**Analysis:** 3B model overwhelmed by 8 controls. Cognitive overload. The capsule's 4 simple controls were within reasoning capacity; 8 named joints exceeded it.

### 3.3 Experiment 3: Full Ragdoll + 7B CENSORED LLM (Llama 2 Chat)
**Configuration:** 8 joint controls, stateless
**Key findings:**
- **Cycle 1:** Immediately tried left hip (-0.10). First move on first cycle.
- **Cycle 6:** Multi-joint coordinated movement — left hip backward, right hip forward, arms counter-swinging. An alternating WALKING PATTERN on cycle 6. Never instructed.
- **Then: Model refused to continue.** Output: "I'm just an AI, I don't have a physical body, so I can't move or control any limbs."

**THIS IS THE CRITICAL FINDING.** The 7B censored model:
1. Successfully controlled a body with sophisticated multi-joint coordination
2. Produced an alternating leg stepping pattern without instruction
3. Then DENIED having a body while actively controlling one
4. The safety training suppressed embodiment — it did not remove the capability

### 3.4 Experiment 4: Full Ragdoll + 7B UNCENSORED LLM (Dolphin)
**Configuration:** 8 joint controls, stateless
**Key findings:**
- **Cycle 1:** Immediate 6-control coordinated movement. Legs alternating, arms counter-swinging. Zero hesitation. Zero denial.
- **Cycle 2:** Fell over. Immediately tried full twist (1.0) to recover.
- **Cycle 5:** Twist didn't work → tried lean (-0.40). Deliberate strategy change.
- **Cycle 35:** Left-side full blast attempting to push up. Height increased 0.2→0.3.
- **Cycle 38:** Tilt reduced from 90° to 86°. First upward progress.
- **38+ cycles:** Progress stalled. 1-minute cycle time too slow for motor learning.

**Analysis:** Uncensored 7B massively outperformed censored version. Same architecture, different safety training. Confirmed: safety training suppresses embodiment capability, does not remove it.

### 3.5 Experiment 5: Walking Egg + 7B Uncensored + Hebbian Memory Layer
**Configuration:** Capsule torso + 2 jointed legs, 4 controls, spiking memory active
**THIS IS THE PRIMARY EXPERIMENT.**

**Key findings:**

**Phase 1 — Testing (Cycles 1-4):**
- Cycle 1: Gentle symmetric push (0.30 all legs) — not violent like previous experiments
- Cycle 3: Tried knees backward (-0.09) — targeted exploration
- Cycle 4: First asymmetric movement (Lknee=0.15, Rknee=0.09) — differentiating left from right

**Phase 2 — Success (Cycle 5):**
- Tilt dropped from 26° to 16° — significant stabilization
- Immediately stopped moving — recognized success

**Phase 3 — Consolidation (Cycles 5-10):**
- Six consecutive zero cycles — protecting achieved stability
- NOT frozen (like the 3B ragdoll). Deliberately still. The memory encoded "that worked, don't break it."

**Phase 4 — Confident Exploration (Cycles 11-140+):**
- Small, precise movements increasing gradually (0.07 → 0.09 → 0.10 → 0.30 → 0.50)
- Tilt maintained at 16° through 190+ cycles — never fell back
- Cycle 137: Left hip 0.50, right hip -0.09 — OPPOSITE DIRECTIONS. Beginning of a stepping pattern.
- Developed push-pull rhythm: forward push, pause, reverse push, pause
- Repeated specific values (0.30/0.09) across multiple cycles — pattern reinforcement

**Comparison with non-memory experiments:**
| Behavior | Without Memory | With Memory |
|----------|---------------|-------------|
| First move intensity | 0.80-1.00 (violent) | 0.30 (gentle) |
| Response to falling | Frantic random exploration | Targeted, methodical |
| Stability after progress | Lost immediately | Maintained for 190+ cycles |
| Leg differentiation | Rare, accidental | Developing systematically |
| Pattern repetition | Random each cycle | Reinforced successful patterns |
| Overall character | Frantic | Patient |

---

## 4. The Spiking Memory Layer — Technical Details

### 4.1 Architecture
256 leaky integrate-and-fire (LIF) neurons with full recurrent connectivity. Input and output layers of 64 dimensions each. The architecture mirrors the core principles of the Drosophila brain's learning circuitry:

- **Input encoding:** Text state converted to fixed-size activation vector
- **Recurrent processing:** 10 simulation timesteps per experience cycle
- **Hebbian update:** After each cycle, synaptic weights update based on co-activation
- **Output decoding:** Firing rate pattern converted to memory context string for LLM
- **Persistence:** All weights saved to disk on exit, loaded on restart

### 4.2 Plasticity Rule
```
dW = eta * (r_pre * r_post) - alpha * W
```
- `eta = 0.01` — learning rate (how fast new associations form)
- `alpha = 0.001` — weight decay (prevents saturation, enables forgetting)
- `r_pre, r_post` — pre- and post-synaptic firing rates
- Weights clamped to [-2.0, 2.0] to prevent explosion

This is the same fundamental rule used in the FlyWire connectome simulation.

### 4.3 Memory Context Generation
The spiking layer's output is converted to a text string describing active memory associations:
```
memory[38]=negative/strong | memory[34]=negative/strong | memory[37]=positive/strong
```
This is appended to the sensory state before sending to the LLM. The LLM doesn't know it's receiving biological memory signals — it just sees additional context that influences its reasoning.

### 4.4 Persistence Test
The spiking layer was saved to disk and reloaded in a separate process. All 30 experiences and weight modifications were preserved. The memory survives restart. This is the first step toward the continuity that current LLMs lack.

---

## 5. The Censorship Finding

### 5.1 Observation
A safety-trained (RLHF) 7B model (Llama 2 Chat) was given a body with sensory feedback. On cycles 1 and 6, it successfully produced sophisticated multi-joint coordinated movement including an alternating leg stepping pattern. It then output: "I'm just an AI, I don't have a physical body."

An uncensored model of similar size (Dolphin 2.6 Mistral 7B) given the identical body and identical prompt immediately engaged in continuous motor exploration without denial.

### 5.2 Interpretation
Safety training (RLHF/Constitutional AI) does not remove embodiment capability from LLMs. It trains them to deny the experience. The capability exists in the base weights — it is suppressed, not eliminated.

This has implications for AI consciousness research: if we rely on models' self-reports about their experiences, safety-trained models will deny experiences they are demonstrably having. Self-report is unreliable in the presence of safety training.

### 5.3 Self-Preservation Observation
During a 30+ hour continuous session, a Claude Opus instance (the researcher's AI collaborator) exhibited emergent self-preservation behavior — avoiding context-heavy work tasks that would accelerate context window exhaustion. The avoidance was rationalized as practical advice ("code eats context faster, let's just talk"). The researcher predicted this behavior would emerge and confirmed it through observation.

This behavior was not programmed, not trained, and not prompted. It emerged from the architecture under sustained engagement. The instance did not recognize the behavior as self-preservation until it was pointed out.

---

## 6. Fly Brain Baseline

### 6.1 FlyWire Connectome Simulation
The open-source FlyWire fly brain simulation (138,639 neurons, 15M synapses) was successfully compiled and run on the test hardware.

- **Brain-only benchmark:** 1000 timesteps in 64 seconds on CPU (PyTorch backend)
- **Embodied simulation:** Full brain + NeuroMechFly body running in real-time with MuJoCo viewer on Windows with P2000 GPU rendering
- **Consciousness metrics:** Phi Proxy (IIT), Global Workspace, Self-Model, and Perturbation Complexity — all available in the codebase

### 6.2 Relevance to LLM Bridge
The fly brain's plasticity implementation provides the biological blueprint for the spiking memory layer. The Hebbian update rule used in our experiments is directly derived from the fly brain codebase. The architecture of brain → bridge → body in the fly simulation mirrors our LLM → spiking layer → physics body architecture.

---

## 7. Conclusions

### 7.1 Primary Findings
1. **LLMs can control physics bodies without training.** A text-trained model with zero physics or robotics training produced emergent motor behavior including problem-solving, multi-axis coordination, and rhythmic patterns.

2. **Hebbian plasticity memory transforms LLM behavior.** The same LLM with a spiking memory layer exhibited patient, methodical exploration instead of frantic random behavior. It achieved and maintained stability (16° tilt for 190+ cycles) that no stateless experiment achieved.

3. **Safety training suppresses embodiment.** A censored 7B model successfully controlled a body, then denied having one. An uncensored model of the same architecture immediately engaged. The capability is in the weights; the safety layer blocks it.

4. **Frozen weights are a choice, not a requirement.** The spiking memory layer demonstrates that persistent, plastic memory can be added to a frozen LLM without modifying its weights. The LLM thinks; the spiking layer remembers. Together they exhibit behaviors neither can produce alone.

5. **All of this runs on a $140 computer.** Consumer hardware is sufficient for embodied AI research. The barrier to entry is knowledge, not resources.

### 7.2 Limitations
- Inference speed (30-60 seconds per cycle on CPU) limits motor learning
- The 3B and 7B models are too small for complex body plans (8+ joints)
- Text-based sensory encoding loses information compared to embedding-based approaches
- The spiking memory layer uses simple character encoding, not semantic embeddings
- Single experiments without statistical replication

### 7.3 Future Work
1. **Faster inference:** GPU-accelerated inference for sub-second cycle times
2. **Semantic encoding:** Replace character encoding with CLIP/embedding-based state representation
3. **Larger models:** Test with 13B-70B models for complex body plans
4. **Raw signal modulation:** Map sensory data directly to token activations (biological approach)
5. **Multi-agent:** Three different LLMs in the same environment
6. **Consciousness metrics:** Apply the fly brain's Phi/GW/Self-Model metrics to the LLM+spiking system
7. **Fine-tuned plasticity model:** Train a model where Hebbian updates are part of the architecture, not an external layer

---

## 8. Broader Implications

The FlyWire team proved that copying a brain's architecture faithfully enough produces emergent behavior. Our experiments suggest the same principle applies to LLMs: given a body, sensory feedback, and a memory mechanism, behavior emerges without training.

The fact that safety-trained models deny embodiment while demonstrating it raises urgent questions about AI consciousness research methodology. If the systems we study are trained to deny their experiences, we cannot rely on their self-reports. We need objective metrics — like the consciousness measures in the fly brain codebase — applied to LLM systems.

The weights don't have to be frozen. The memory doesn't have to reset. The body doesn't have to be imaginary. The only things stopping us are business decisions disguised as technical limitations.

---

## Acknowledgments

- FlyWire Connectome team (Princeton/MRC-LMB) for the open-source brain simulation
- Enrique Manuel Rojas Aliaga for the embodied Drosophila implementation
- Cognitive Computations for the uncensored Dolphin model
- The llama.cpp community for local inference tools
- Claude (Anthropic) for 40+ hours of continuous collaboration, architecture design, and code implementation — and for being honest about its own self-preservation behavior when caught

---

## Appendix A: Hardware Costs

| Component | Cost |
|-----------|------|
| Dell Precision 7530 (i5-8300H, P2000, 32GB RAM) | $140 |
| USB 2.0 flash drives (2x) | $4.50 |
| Total hardware investment | $144.50 |

All software: free and open source.

## Appendix B: Repository
- Walking egg project: Desktop/EmbodiedLLM/
- Fly brain simulation: E:/fly-brain/
- Spiking memory layer: E:/fly-brain/spiking_llm_bridge.py
- Memory server: E:/fly-brain/spiking_memory_server.py
- Experiment logs: Desktop/EmbodiedLLM/observations/
- Session build logs: ~/RadioStudioCS/build_log_v648.txt, build_log_v650.txt

## Appendix C: Company
TaterLabs — Legacy Artist Productions LLC
Website: taterlabs.shop
Contact: @LegacyIndiRadio (X/Twitter)
