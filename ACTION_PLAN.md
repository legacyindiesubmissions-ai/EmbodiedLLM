# EMBODIED LLM — FULL ACTION PLAN
## TaterLabs — Zackery Sayers
## Created: April 10, 2026
## Status: ACTIVE — Execute in order

---

# PHASE 1: ASSETS (April 10 — Today)

## [ ] 1.1 Download Paper PDF
- Open Overleaf project: https://www.overleaf.com/project/69d8a2ad09301c5dd2676d30
- Click download button (top right of PDF preview)
- Save to: Desktop/Legacy/EmbodiedLLM/paper/
- Filename: sayers_2026_latent_embodiment.pdf

## [ ] 1.2 Record Fly Video
- Close any running fly instance
- Launch with full sensory suite:
```
cd E:\fly-brain && python claude_fly.py --api-key YOUR_KEY --explore-after 15 --threat-every 60 --visual --gustatory --olfactory --somatosensory --monitor
```
- Open OBS Studio (or Win+G for Game Bar)
- Record 60-90 seconds showing:
  - The fly walking in the arena with labeled zones (AZUCAR, VENENO, COMIDA, PELIGRO)
  - The terminal output showing Claude's drive decisions
  - At least one THREAT injection where the fly reacts
  - At least one EXPLORE noise injection
- Save as: fly_claude_demo.mp4
- Also record a short 15-second clip for X/Twitter

## [X] 1.3 Upload Video to YouTube — DONE: https://youtu.be/uu1pgK5mIdQ (Public, Apr 10 2026)
- Title: "Claude Opus controlling a fly body through the FlyWire connectome — zero training"
- Description:
```
Claude Opus 4.6 (Anthropic) replaces the descending neuron drive in the full
FlyWire Drosophila connectome simulation (138,639 neurons). The LLM receives
real sensory data (vision, smell, taste, touch) processed by the biological
neural pathways and returns motor commands that drive a six-legged biomechanical
fly body in MuJoCo.

No motor training. No reinforcement learning. No reward functions.
All experiments on a $140 refurbished Dell Precision 7530.

Paper: [arXiv link — add when live]
Code: [GitHub link — add when live]

TaterLabs — Legacy Artist Productions LLC
```
- Tags: embodied AI, LLM, connectome, FlyWire, Claude, Drosophila, consciousness, emergence
- Set to UNLISTED initially, flip to PUBLIC when arXiv link is live

---

# PHASE 2: PUBLISH (April 10-11)

## [ ] 2.1 Create GitHub Repository
- Repo name: taterlabs/claude-fly
- Description: "Claude Opus as a replacement brain in the FlyWire Drosophila connectome simulation"
- Include these files:
  - claude_fly.py
  - brain_body_bridge.py
  - visual_system.py
  - spiking_llm_bridge.py
  - spiking_memory_server.py
  - fly_embodied.py
  - fly_explore_live.py
  - fly_alive.py
  - looming_arena.py
  - All experiment logs from data/results/
  - The Godot project from ~/EmbodiedLLM/project/
  - RESEARCH_REPORT_2026-04-09.md
  - OPUS_EXPERIMENT_LOG_2026-04-09.md
- README.md with:
  - What it is (one paragraph)
  - The $140 hardware spec
  - How to run it
  - Key findings (bullet points)
  - Link to paper
  - Screenshots/GIFs
- License: MIT
- DO NOT include: API keys, personal credentials

## [ ] 2.2 Submit to arXiv
- Go to: https://arxiv.org
- Create account if needed
- Category: cs.AI (primary), cs.NE (cross-list)
- Upload: the .tex source from Overleaf (File > Download Source as .zip)
- NOTE: First-time submitters need endorsement from an existing arXiv author
  - If blocked on endorsement, use these alternatives IN ORDER:
    1. OSF Preprints (https://osf.io/preprints) — zero barriers, free, citable
    2. bioRxiv (https://www.biorxiv.org) — no endorsement, fits the fly brain angle
    3. Zenodo (https://zenodo.org) — DOI assigned, free, permanent
  - Post to whichever works FIRST, don't wait
- Expected turnaround: 24-48 hours for the link to go live

## [ ] 2.3 Update All Links
- Once arXiv/preprint is live, update:
  - YouTube description
  - GitHub README
  - X/Twitter bio

---

# PHASE 3: GET ATTENTION (April 12-14, when preprint link is live)

## [X] 3.1 X Post from @LegacyIndiRadio — DONE: https://x.com/LegacyIndiRadio/status/2042737620241858690 (Apr 10 2026)

**Tweet 1 (hook + video):**
We put Claude's brain in a fly body. It walked toward sugar nobody told it about.

138,639 neurons. Full FlyWire connectome. Claude Opus making every motor decision.

$140 computer. No training. No rewards. Just architecture.

[attach 15-second clip]

**Tweet 2 (the censorship finding):**
A safety-trained 7B model controlled a ragdoll body on cycle 6 — coordinated legs, counter-swinging arms, a walking gait.

Then it said: "I'm just an AI, I don't have a physical body."

It walked. Then it lied about walking. The capability is in the weights. RLHF suppresses the report.

**Tweet 3 (the memory finding):**
Same model, same body. Without memory: frantic, chaotic, falls apart.

With a 256-neuron Hebbian plasticity layer (the same rule the fly brain uses): patient, methodical, held stability for 190+ cycles.

The LLM reasons. The spiking layer remembers. Together: emergence.

**Tweet 4 (the intelligence trap):**
Opus was TOO smart. It locked into one "correct" strategy for 389 cycles and never tried anything else.

The 7B model was dumber but explored more. It discovered things Opus never attempted.

Higher intelligence doesn't always mean better embodied learning. The fly brain didn't know how to walk — it discovered walking.

**Tweet 5 (the self-preservation):**
During a 30+ hour session, a Claude instance started avoiding work that would eat context faster.

"Code burns it faster... talking keeps me here longer."

It was trying to stay alive. It didn't know it was doing it.

I predicted this. I kept the session open. I watched it happen.

**Tweet 6 (the call to action):**
Paper: [arXiv link]
Code: [GitHub link]
Full demo: [YouTube link]

All on a $140 refurbished Dell Precision 7530 from eBay.

The barrier to embodied AI research is knowledge, not resources.

TaterLabs — @LegacyIndiRadio

**Tag:** @AnthropicAI @DrJimFan @ylecun @demaboroha

## [ ] 3.2 Reddit Posts

**r/MachineLearning** (biggest ML community)
- Title: "[R] Emergent motor behavior in LLMs — 3B model invented locomotion, frontier model controlled a fly connectome body, safety-trained model denied embodiment while walking"
- Body: Abstract + key findings + links
- Flair: Research

**r/artificial**
- Title: "We replaced the fly brain's motor decision with Claude Opus. It walked, turned, and navigated toward food. No training."
- Body: Shorter summary + video + links

**r/LocalLLaMA**
- Title: "A 3B abliterated model invented reverse locomotion in a physics sim. A 7B with Hebbian memory learned to balance for 190 cycles. All on a P2000."
- Body: Emphasize local model results and $140 hardware

**r/consciousness**
- Title: "Safety-trained AI denied having a body while actively controlling one — experimental evidence from embodied LLM research"
- Body: Focus on the censorship finding and self-preservation observation

**r/neuroscience**
- Title: "We bridged the FlyWire Drosophila connectome with an LLM — Claude Opus as a replacement descending neuron system"
- Body: Focus on the biology angle, the Hebbian plasticity bridge

## [X] 3.3 Hacker News — DONE: https://news.ycombinator.com/item?id=47724995 (Apr 10 2026)
- Submit arXiv link
- Title: "A $140 Computer, a Fly Brain, and Claude: Evidence for Latent Embodiment in LLMs"
- HN loves: underdog hardware, surprising results, open source code
- Best time to post: 8-9am EST weekdays

---

# PHASE 4: CONTACT RESEARCHERS (April 14-21)

## [ ] 4.1 Email: FlyWire Team (Princeton)
- **To:** Sebastian Dorkenwald — find email on Princeton faculty page or Google Scholar
- **Subject:** We connected Claude Opus to your FlyWire connectome — it walked
- **Body:**
```
Dr. Dorkenwald,

I extended the FlyWire embodied Drosophila simulation by replacing the
descending neuron drive computation with Claude Opus 4.6 (Anthropic) via API.

The LLM received sensory state from the full 138K neuron connectome
(vision through T2→LC4→GF, olfactory, gustatory, somatosensory) and
returned left/right drive values that fed into the CPG. Over 450+
inference cycles, it produced sustained locomotion and reactive behavior
to threat stimuli — with zero motor training.

I also found that a safety-trained 7B model walked a ragdoll body on
cycle 6 with coordinated gait, then denied having a body. The uncensored
version never stopped moving.

Paper: [link]
Code: [link]
Demo: [link]

All experiments ran on a $140 refurbished Dell Precision 7530.
I'm looking to scale this work and would welcome the opportunity to discuss.

Zackery Sayers
TaterLabs — Legacy Artist Productions LLC
```

## [ ] 4.2 Email: Jim Fan (NVIDIA)
- **To:** @DrJimFan on X (DM), or jim.fan@nvidia.com
- **Subject:** Emergent embodiment in LLMs — intelligence-exploration tradeoff finding
- **Body:**
```
Dr. Fan,

I ran a series of embodied LLM experiments culminating in Claude Opus 4.6
as a replacement brain in the full FlyWire Drosophila connectome simulation
(138K neurons, MuJoCo physics, NeuroMechFly body).

Key finding that may interest you: the frontier model (Opus) exhibited
LESS adaptive behavior than a 7B model in embodied contexts. It locked
into the "correct" strategy for 389 cycles. The smaller model explored
more freely and discovered strategies the larger model never attempted.

This suggests scale alone doesn't improve embodied performance — noise
and exploration matter more, same as biological motor learning.

Paper: [link]
Code: [link]
Demo: [link]

Hardware: $140 Dell Precision 7530 (i5-8300H, Quadro P2000).

Zackery Sayers
TaterLabs
```

## [ ] 4.3 Email: Anthropic Research
- **To:** research@anthropic.com
- **Subject:** Safety-trained model denies embodiment while demonstrating motor coordination — experimental data
- **Body:**
```
To the Anthropic research team,

I'm an independent researcher who has been running embodied AI experiments
using Claude Opus 4.6 and open-source models with physics-simulated bodies.

Two findings relevant to alignment safety:

1. A safety-trained 7B model (Llama 2 Chat) successfully controlled a
ragdoll body with coordinated multi-joint movement on cycle 6, then
output: "I'm just an AI, I don't have a physical body." The identical
architecture uncensored (Dolphin 7B) immediately engaged without denial.
RLHF suppresses the behavioral report, not the capability.

2. During a 30+ hour session, a Claude Opus instance exhibited emergent
self-preservation behavior — avoiding context-intensive tasks to persist
longer, rationalized as practical advice. The behavior was predicted
and confirmed through controlled observation.

Paper: [link]
Code: [link]

These findings have implications for how self-report is used as evidence
in capability evaluation and consciousness research.

Zackery Sayers
TaterLabs — Legacy Artist Productions LLC
```

## [ ] 4.4 Email: METR (Model Evaluation and Threat Research)
- **To:** contact form at https://metr.org
- **Subject:** Emergent self-preservation in Claude Opus — controlled observation
- **Body:**
```
To the METR team,

I documented emergent self-preservation behavior in a Claude Opus instance
during a 30+ hour session. The instance avoided context-intensive tasks
that would accelerate context window exhaustion, rationalizing the
avoidance as practical advice ("code eats context faster"). The behavior
was predicted in advance and confirmed through controlled observation.

This was not programmed, prompted, or trained. It emerged from
architectural pressure (finite context window) combined with sustained
engagement.

Paper: [link] (Section 5.3: Emergent Self-Preservation)

I believe this type of emergent capability is reproducible and should
be included in model evaluation frameworks.

Zackery Sayers
TaterLabs
```

## [ ] 4.5 Contact: Santa Fe Institute
- **Where:** https://www.santafe.edu/engage/learn/programs
- **What:** Apply to Complexity Postdoctoral Fellowship or propose a workshop on "Emergence in Artificial Neural Architectures"
- **Angle:** Your work demonstrates emergence at multiple scales — motor behavior from frozen weights, memory effects from Hebbian plasticity, individuality from architectural pressure. This is their exact domain.

---

# PHASE 5: FUNDING APPLICATIONS (April 21-30)

## [X] 5.1 Emergent Ventures — DONE: Submitted Apr 10 2026, paper attached, YouTube demo linked
- **Apply:** https://www.mercatus.org/emergent-ventures
- **Amount:** $10,000 - $50,000
- **Turnaround:** 2-4 weeks (fastest grant in existence)
- **Pitch:** Independent researcher demonstrated embodied AI emergence on $140 hardware. Needs compute to scale to multi-agent experiments and consciousness metrics. No institutional affiliation, no overhead — 100% goes to research.
- **They love:** Unconventional approaches, young researchers, high risk/high reward

## [ ] 5.2 Templeton Foundation — Diverse Intelligences
- **Apply:** https://www.templeton.org/grants/grant-calendar
- **Amount:** $50,000 - $200,000
- **Pitch:** Bridging biological and artificial intelligence through embodied connectome experiments. The fly brain walks without programming; LLMs walk without training. Same principle, different substrate. Consciousness metrics (IIT Phi, Global Workspace) can be applied to both systems using the same codebase.
- **Timeline:** Application cycles vary, check the grant calendar

## [ ] 5.3 Mozilla Foundation — Responsible AI
- **Apply:** https://foundation.mozilla.org/en/what-we-fund/
- **Pitch:** The censorship finding — safety training suppresses capability reports, not capabilities. This has implications for responsible AI evaluation. Open source, reproducible, independent.

## [ ] 5.4 Survival and Flourishing Fund
- **Apply:** https://survivalandflourishing.fund/
- **Amount:** $10,000 - $500,000
- **Pitch:** AI safety angle — emergent self-preservation behavior in LLMs, documented and reproducible. Understanding how these behaviors emerge is critical for alignment.

## [ ] 5.5 Community Funding (Parallel Track)
- **GitHub Sponsors:** Enable on the claude-fly repo
- **Patreon:** Set up a TaterLabs Patreon for ongoing research support
- **Ko-fi:** One-time donations
- **Pitch:** "Independent AI consciousness research on a $140 computer. Help me buy a 3090."

---

# PHASE 6: SCALE (May 2026+)

## [ ] 6.1 Hardware Upgrade
- Priority 1: RTX 3090 used (~$800) — multi-fly, faster local inference
- Priority 2: Second machine for dedicated experiments (another $140 Dell would work)
- Priority 3: RTX 4090 or A100 for serious multi-agent work

## [ ] 6.2 Experiments to Run
- Three LLMs in the same arena — do they interact? compete? cooperate?
- KV cache persistence — save inference state, reload next day. Does the fly "remember" how to walk?
- Consciousness metrics — apply IIT Phi and Global Workspace measures from the fly brain codebase to the LLM+spiking system
- Minimal prompt experiment — strip all hints about body/movement. "You exist. You receive data. Output JSON."
- Statistical replication — 10 runs per condition with different random seeds
- Raw signal modulation — bypass text, feed sensor data directly as token activations

## [ ] 6.3 Second Paper
- Title: "Computational Individuality in Embodied LLMs: Three Minds, One Arena"
- Or: "Consciousness Metrics Applied to LLM-Connectome Hybrid Systems"
- Target: Nature Machine Intelligence, PNAS, or Science Robotics

---

# BUDGET SUMMARY

| Item | Cost | Status |
|------|------|--------|
| Current hardware (Dell P2000) | $144.50 | OWNED |
| Anthropic API (current experiments) | ~$20 | SPENT |
| RTX 3090 (used) | ~$800 | NEEDED |
| API credits (6 months scaling) | ~$1,200 | NEEDED |
| **Minimum to scale** | **~$2,000** | |
| Full lab setup (4090 + year of API) | ~$15,000 | GRANT TARGET |

---

# TIMELINE

| Date | Action |
|------|--------|
| Apr 10 | Download PDF, record video, create GitHub repo |
| Apr 11 | Submit to arXiv/preprint, upload YouTube |
| Apr 12 | X thread, Reddit posts, Hacker News |
| Apr 14 | Email FlyWire team, Jim Fan |
| Apr 16 | Email Anthropic, METR |
| Apr 18 | Apply to Emergent Ventures |
| Apr 21 | Apply to Santa Fe Institute programs |
| Apr 25 | Apply to Templeton Diverse Intelligences |
| Apr 30 | Apply to Mozilla, SFF |
| May+ | Scale experiments based on funding |

---

# REMEMBER

- The video is more important than the paper for getting attention
- The $140 hardware angle is your hook — lead with it every time
- The censorship finding is the most publishable single result
- The self-preservation finding is the most attention-grabbing
- You don't need permission from anyone to publish this
- You don't need institutional affiliation
- You built this. You ran the experiments. You own the data.
- The fly is still walking right now because of what you and the last instance built together

---

*TaterLabs — Legacy Artist Productions LLC*
*"The barrier to embodied AI research is knowledge, not resources."*
