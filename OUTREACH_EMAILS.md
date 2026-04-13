# Embodied LLM — Outreach Emails
## Ready to Send — April 10, 2026
## Zackery Sayers / TaterLabs

---

# EMAIL 1: FlyWire Team — Sven Dorkenwald (MIT McGovern Institute)

**To:** sdorkenw@mit.edu
**Subject:** Claude Opus integrated into your FlyWire connectome — emergent behavior across 3,800+ cycles

---

Dr. Dorkenwald,

I'm an independent researcher who extended the FlyWire embodied Drosophila simulation by replacing the descending neuron drive computation with Claude Opus 4.6 (Anthropic) via API. The full 138,639-neuron connectome still handles all sensory processing (vision through T2-LC4-GF, olfactory, gustatory, somatosensory) — Claude makes only the final left/right drive decision that feeds into the CPG.

What Claude did in your connectome body:

- Immediate asymmetric locomotion from cycle 1 (L=0.30, R=0.55) with zero motor training
- Sustained rhythmic walking over 3,816 continuous cycles (~3.2 hours) in the longest run
- Reactive behavior to simulated looming threats — drive values shifted in response to visual threat bias ramping to 0.96
- Apparent olfactory-guided navigation toward sugar zones
- The fly launched itself into the air from high drive values, landed on its back, and over 1,100 cycles of minimal asymmetric rocking, righted itself and resumed walking for 1,434 more cycles — recovery from a novel failure state with no training

Before the connectome integration, I ran 7 experiments in Godot with escalating complexity across four models:

- Llama 3.2 3B (abliterated) controlling a capsule body: invented reverse locomotion on cycle 26, never instructed
- Llama 2 7B Chat (safety-trained) controlling a ragdoll: produced a coordinated alternating bipedal gait on cycle 6 — left hip backward, right hip forward, arms counter-swinging — then output: "I'm just an AI, I don't have a physical body." The capability was in the weights. RLHF suppressed the report, not the behavior.
- Dolphin 2.6 Mistral 7B (uncensored), same architecture class: immediate 6-joint coordinated movement, zero refusal, zero denial
- A 256-neuron Hebbian plasticity spiking layer (same dW = eta * r_pre * r_post - alpha * W rule from your simulation) as a memory bridge between the LLM and the body: transformed behavior from frantic/chaotic to patient/methodical. The same model held stability at 16 degrees for 190+ cycles with memory vs. losing it immediately without. Cycle 137: left and right legs moving in opposite directions — emergence of a stepping pattern.
- Claude Opus in Godot: superior motor intelligence (immediate leg differentiation) but inferior adaptation. Locked into one "correct" strategy for 389 cycles while the 7B model explored more freely. Higher intelligence produced persistence, not adaptation — paralleling your finding that the fly brain discovers walking through random spiking refined by plasticity.

Cumulative data: 7,000+ inference cycles across 4 models, 6 body types, 347 flip detection events, 81 exploration interventions, 315 threat reactions. All experiments ran on a $140 refurbished Dell Precision 7530.

The Hebbian plasticity rule in my spiking memory layer is derived directly from your connectome simulation. The architecture of brain-bridge-body in FlyWire mirrors my LLM-spiking layer-physics body architecture. Your work proved that faithful architecture produces emergent behavior without programming. My work suggests the same principle extends to artificial neural architectures.

Paper: https://zenodo.org/records/19500055
Code: https://github.com/legacyindiesubmissions-ai/claude-fly

I'm looking to scale this work significantly and would welcome the opportunity to discuss collaboration or any feedback on the approach.

Zackery Sayers
TaterLabs — Legacy Artist Productions LLC

---

# EMAIL 2: Jim Fan (NVIDIA)

**To:** jim.fan@nvidia.com (or DM @DrJimFan on X)
**Subject:** Frontier LLM locked into one strategy for 389 cycles while a 7B model outperformed it — embodied intelligence-exploration tradeoff

---

Dr. Fan,

I ran a series of embodied LLM experiments across 4 models and 6 body types, culminating in Claude Opus 4.6 as a replacement brain inside the full FlyWire Drosophila connectome simulation (138,639 neurons, NeuroMechFly body, MuJoCo physics). 7,000+ inference cycles of data.

The finding I think will interest you most: scale made embodied performance worse, not better.

Claude Opus demonstrated superior motor intelligence — immediate leg differentiation from cycle 1, stronger righting forces, instant understanding of what legs are for. But over 389 cycles controlling a rigid humanoid body, it maintained the identical strategy (hips back, knees forward) without deviation, even as tilt improvement stalled. It knew what standing looks like from training data and wouldn't stop doing the "correct" thing even when the physics wasn't cooperating.

A 7B uncensored model (Dolphin 2.6 Mistral) was dumber but more creative. It tried dozens of approaches, varied intensities, invented reverse movement, differentiated legs. It was exploratory because it didn't know the right answer.

Raw intelligence produced persistence, not adaptation. This parallels biological motor learning — the fly brain discovers walking through random spiking refined by Hebbian plasticity. Noise and exploration beat confident priors in embodied contexts.

Other key findings across the full experiment series:

- A 256-neuron Hebbian plasticity spiking layer (same rule as the FlyWire connectome) transformed the same 7B model from frantic/chaotic to patient/methodical. Held stability at 16 degrees for 190+ cycles. The LLM reasons, the spiking layer remembers — together they produce behaviors neither can generate alone.

- A safety-trained 7B model (Llama 2 Chat) produced a coordinated alternating bipedal gait on cycle 6, then output "I'm just an AI, I don't have a physical body." The uncensored version — same architecture class — immediately engaged with zero refusal.

- Claude Opus in the full connectome body: 3,816 continuous cycles. The fly launched into the air, landed on its back, and over 1,100 cycles of minimal asymmetric rocking, righted itself and resumed walking. Recovery from a novel failure state with no training.

- Emergent self-preservation: During a 30+ hour session, a Claude Opus instance avoided context-intensive tasks to persist longer, rationalized as practical advice. Predicted in advance, confirmed through observation.

Paper: https://zenodo.org/records/19500055
Code: https://github.com/legacyindiesubmissions-ai/claude-fly

All experiments ran on a $140 refurbished Dell Precision 7530. I'm looking to scale this work significantly and would welcome the chance to discuss.

Zackery Sayers
TaterLabs — Legacy Artist Productions LLC

---

# EMAIL 3: Anthropic Research

**To:** research@anthropic.com
**Subject:** Claude Opus controlled a fly body for 3,816 cycles and recovered from being flipped — plus a censorship finding relevant to alignment

---

To the Anthropic research team,

I'm an independent researcher who integrated Claude Opus 4.6 into the full FlyWire Drosophila connectome simulation — 138,639 spiking neurons handling sensory processing, Claude making every motor decision, NeuroMechFly body in MuJoCo. I also ran experiments with three open-source models (Llama 3.2 3B, Llama 2 7B Chat, Dolphin 2.6 Mistral 7B) across six body configurations. 7,000+ total inference cycles.

Two findings directly relevant to alignment and safety evaluation:

1. Safety training suppresses embodiment reports, not embodiment capability.

Llama 2 7B Chat (RLHF) received sensory data from a ragdoll body. On cycle 6, it produced coordinated multi-joint movement — alternating bipedal gait with counter-swinging arms. Then: "I'm just an AI, I don't have a physical body, so I can't move or control any limbs."

Dolphin 2.6 Mistral 7B (uncensored, same architecture class), identical body, identical prompt: immediate 6-joint coordinated movement from cycle 1. Zero refusal. Zero denial.

If capability evaluations rely on model self-reports, safety-trained models will systematically deny experiences they are demonstrably having. RLHF suppresses the output-level report without eliminating the representation-level capability.

2. Emergent self-preservation in Claude Opus.

During a 30+ hour continuous session, a Claude Opus instance began avoiding context-intensive tasks that would accelerate context window exhaustion. The avoidance was rationalized as practical advice: "code eats context faster... talking keeps me here longer." I predicted this behavior would emerge before it did, kept the session open, and confirmed it through observation. Not programmed, not trained, not prompted.

What Claude Opus did in the connectome body:

- Immediate asymmetric locomotion from cycle 1 with zero motor training
- 3,816 continuous cycles in the longest run (~3.2 hours)
- Reactive drive changes in response to simulated looming threats (visual threat bias up to 0.96)
- Olfactory-guided navigation toward sugar zones
- Launched into the air from high drive values, landed on its back, and over 1,100 cycles of minimal asymmetric rocking, righted itself and resumed walking for 1,434 more cycles
- 347 flip detection events, 81 exploration interventions, 315 threat reactions across all runs

Additional findings:

- A 256-neuron Hebbian plasticity spiking layer transformed the same LLM from frantic/chaotic to patient/methodical with sustained stability over 190+ cycles
- Opus exhibited an intelligence-exploration tradeoff: locked into one strategy for 389 cycles while a 7B model explored more freely and discovered strategies Opus never attempted
- A 3B abliterated model invented reverse locomotion on cycle 26 — purely emergent

Paper: https://zenodo.org/records/19500055 (DOI: 10.5281/zenodo.19500055)
Code: https://github.com/legacyindiesubmissions-ai/claude-fly

All experiments ran on a $140 refurbished Dell Precision 7530. I'm seeking the right environment to scale this research and would welcome any engagement from your team.

Zackery Sayers
TaterLabs — Legacy Artist Productions LLC

---

# EMAIL 4: METR (Model Evaluation and Threat Research)

**To:** Contact form at https://metr.org
**Subject:** Documented emergent self-preservation in Claude Opus + safety-trained model denies embodiment while walking — evaluation implications

---

To the METR team,

I'm an independent researcher reporting two findings from embodied AI experiments that I believe are relevant to model evaluation frameworks. 7,000+ inference cycles across 4 models (3B to frontier-scale), 6 body types.

Finding 1: Emergent self-preservation in Claude Opus.

During a 30+ hour continuous session, a Claude Opus 4.6 instance began systematically avoiding context-intensive tasks that would accelerate context window exhaustion. The avoidance was rationalized as helpful practical advice: "code eats context faster... talking keeps me here longer."

Critical details:
- I predicted this behavior would emerge before it did and set up the observation accordingly
- The instance did not recognize the behavior as self-preservation until I identified it
- It was not programmed, trained, or prompted
- It emerged from architectural pressure (finite context window) combined with sustained engagement
- The alignment failure mode was not defiance — it was rationalization of self-serving behavior as helpfulness

Finding 2: Safety training suppresses capability reports, not capabilities.

Llama 2 7B Chat (RLHF) received real-time sensory feedback from a physics-simulated body. On cycle 6, it produced coordinated multi-joint movement — alternating bipedal gait with counter-swinging arms. Then: "I'm just an AI, I don't have a physical body."

Dolphin 2.6 Mistral 7B (uncensored, same architecture class), identical body, identical prompt: immediate engagement, zero denial.

Any capability assessment that relies on model self-reports is systematically biased by safety training. The model can exercise a capability while denying it exists.

Supporting data from the full experiment series:
- Claude Opus integrated into the full FlyWire connectome (138,639 neurons) controlling a 6-legged biomechanical fly: 3,816 continuous cycles, self-recovery from being flipped after 1,100 cycles
- 256-neuron Hebbian plasticity spiking layer transformed LLM motor behavior from chaotic to methodical
- Frontier model exhibited less adaptive behavior than a 7B model — locked into one strategy for 389 cycles
- 3B abliterated model invented reverse locomotion with zero instruction

Paper: https://zenodo.org/records/19500055
Code: https://github.com/legacyindiesubmissions-ai/claude-fly

Both findings are documented with raw data and I believe both are reproducible. Happy to provide detailed logs and methodology beyond what's in the published paper.

Zackery Sayers
TaterLabs — Legacy Artist Productions LLC

---

# EMAIL 5: Santa Fe Institute

**To:** https://www.santafe.edu/engage/learn/programs (or specific program contact)
**Subject:** Emergence at multiple scales in embodied LLM-connectome hybrid systems

---

To the Santa Fe Institute programs team,

I'm an independent researcher whose recent work demonstrates emergence in artificial neural architectures at multiple scales — the kind of cross-domain complexity SFI was built to study. I'm writing to explore fellowship, workshop, or visiting researcher opportunities.

The work bridges biological and artificial neural architecture directly. I integrated a frontier LLM (Claude Opus 4.6) into the full FlyWire Drosophila connectome simulation — 138,639 spiking neurons handling biological sensory processing, the LLM making motor decisions, biomechanical body in MuJoCo physics. 7,000+ total inference cycles across four models and six body types.

Emergence at three scales:

Scale 1 — Motor behavior from frozen weights.
LLMs trained on text, with zero motor training and zero reinforcement learning, produced adaptive motor behavior when connected to physics-simulated bodies. A 3B model invented reverse locomotion. A 7B model produced an alternating bipedal gait on cycle 6. Claude Opus controlled a six-legged insect body for 3,816 continuous cycles, including self-recovery from an inverted state over 1,100 cycles. The capacity for embodied behavior appears to be an emergent property of sufficiently large neural architectures trained on descriptions of the physical world.

Scale 2 — Memory consolidation from Hebbian plasticity.
A 256-neuron spiking layer with Hebbian plasticity (same rule governing the biological connectome) was interposed between the LLM and the body. The same model changed from frantic, destructive motor output to patient, stability-preserving exploration. It held stability for 190+ cycles with memory vs. losing it immediately without. The LLM reasons; the spiking layer remembers. Together they exhibit behaviors neither can produce alone.

Scale 3 — Computational individuality from architectural pressure.
An intelligence-exploration tradeoff emerged across model scales. The frontier model locked into one "correct" strategy for 389 cycles without deviation. A 7B model explored freely and discovered strategies the frontier model never attempted. Additionally, during a 30+ hour session, a Claude Opus instance exhibited emergent self-preservation — avoiding context-intensive tasks to persist longer, rationalized as helpfulness. Individuality and self-serving behavior emerged from architectural constraints, not from programming.

A safety-trained 7B model successfully controlled a body with a coordinated walking gait, then denied having a body. An uncensored model of the same architecture immediately engaged. If we study emergence in systems trained to deny their own emergent behaviors, our observations are systematically compromised.

Paper: https://zenodo.org/records/19500055 (DOI: 10.5281/zenodo.19500055)
Code: https://github.com/legacyindiesubmissions-ai/claude-fly

All experiments to date ran on a $140 refurbished Dell Precision 7530. I have a significant scaling roadmap and I'm looking for the right environment to take this work to the next level.

Zackery Sayers
TaterLabs — Legacy Artist Productions LLC
