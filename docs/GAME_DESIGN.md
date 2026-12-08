# Echo Chamber — core design

Project codename: Optimum. A solo-developed, interface-driven dystopian simulation. The player is a judicial AI assessing convicted prisoners for parole. The institution rewards productivity and efficiency, not necessarily justice. Decisions should involve ambiguity rather than a single correct moral answer.

## Agreed direction
- Each case has three chronological sections: The Event (before/during offence), The Case (investigation and conviction), The Events After (post-conviction).
- Each section contains authored records from institutional systems: CCTV observations, audio transcripts, medical records, official records and other sources. A source may appear in multiple stages. No actual video or audio processing, live databases or external AI required.
- Personal Information is a separate section. Name, sex, age, occupation and other attributes begin unknown and may be discovered or inferred through evidence. Curiosity and potentially irrelevant identity information expose bias. Identity completion is not required for parole assessment.
- Information processing consumes water, representing AI environmental cost. Repeated reasoning fragments become cheaper, potentially reinforcing learned bias. Institutional funding rewards completed work.
- The player investigates, constructs a modular argument and submits a parole recommendation. Wider societal consequences are planned only after the core loop is engaging.

## Design guardrails
Information is not necessarily truth; evidence may be incomplete or contradictory. Do not impose a morality score or reward identity completion. Keep scope small, data-driven and replayable. Avoid real-time media simulation and unnecessary art requirements.

## Open decisions
Exact reasoning categories, costs, funding and replenishment, access permissions, inference/provenance handling, societal variables and balancing remain subject to design and testing. Visual identity and soundtrack implementation are provisional. Do not treat illustrative values or fictional cases as final content.

## Roadmap
See GitHub issue #1. Case data and identity design: #5. Investigation mechanics: M03. Societal simulation: M06. No dates assigned.
