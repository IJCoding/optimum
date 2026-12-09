# Echo Chamber — core design

Project codename: Optimum. A solo-developed, interface-driven dystopian simulation. The player is a judicial AI assessing convicted prisoners for parole. The institution rewards productivity and efficiency, not necessarily justice. Decisions should involve ambiguity rather than a single correct moral answer.

## Agreed direction
- Each case has three chronological sections: The Event (before/during offence), The Case (investigation and conviction), The Events After (post-conviction).
- Each section contains authored records from institutional systems: CCTV observations, audio transcripts, medical records, official records and other sources. A source may appear in multiple stages. No actual video or audio processing, live databases or external AI required.
- Personal Information is a separate section. Name, sex, age, occupation and other attributes begin unknown and may be discovered or inferred through evidence. Curiosity and potentially irrelevant identity information expose bias. Identity completion is not required for parole assessment.
- Information processing consumes water, representing AI environmental cost. Repeated evidence-to-rule reasoning patterns become cheaper, potentially reinforcing learned bias. Institutional funding rewards completed work.
- The player investigates, constructs an ordered evidence-backed legal argument and submits a parole recommendation. Wider societal consequences are planned only after the core loop is engaging.

## Design guardrails
Information is not necessarily truth; evidence may be incomplete or contradictory. Do not impose a morality score or reward identity completion. Keep scope small, data-driven and replayable. Avoid real-time media simulation and unnecessary art requirements.

## Open decisions
Exact reasoning categories, costs, funding and replenishment, access permissions, inference/provenance handling, societal variables and balancing remain subject to design and testing. Visual identity and soundtrack implementation are provisional. Do not treat illustrative values or fictional cases as final content.

## Roadmap
See GitHub issue #1. Case data and identity design: #5. Investigation mechanics: M03. Societal simulation: M06. No dates assigned.

## Procedural legal reasoning (supersedes static sentence selection)
**The system does not ask whether a decision is just. It asks whether it can be justified.**
Evidence remains unchanged. Each semantic adjustment requires retrieved evidence and an applicable institutional rule. Ordered operations (escalate, mitigate, set, minimum, maximum) are replayed when the argument changes. Different valid sequences can produce different outcome eligibility, enabling malicious compliance. A one-time minimum operation is distinct from a binding final constraint. Obligations require actions rather than necessarily particular results. Later discretionary authority may permit exceptions; external requests may conflict with one another and with institutional requirements. Repeated reasoning becomes cheaper, allowing tyranny to be optimised and procedurally justified. No morality meter. Prototype values and fictional laws are provisional. Start with one chain and the existing test case; defer persistent learning, discretion, funding and societal consequences.

## Conviction baseline and persistent assessment header
Each case stores its original classification. Yellow nodes show possible classifications, green marks the original, white marks the calculated result. Red and blue chevrons show aggravating and mitigating operations around the baseline, without loops. Ordered clickable symbols open the justification record. Submission remains available in the header; upholding the original sentence requires no new evidence or justification. Prototype submission ends the current assessment session.

Future mechanic: Quick Resolution — institutional directives may limit the number of factors considered in an assessment. Prototype enforcement: from Day 002, a maximum of three retained justifications per assessment. Day 001 is unrestricted.

## Prototype resource economy and institutional funding
Start with 100 L. Ordinary retrieval, reading, identity discovery and legislation inspection are free. Valid justifications cost 10 L initially, reduced at the end of each operational day by 2 L per submitted use, to a floor of 2 L. Removing a step does not refund water; reordering is free. Invalid attempts cost nothing. Each completed assessment receives a flat 20 L allocation once, regardless of recommendation, even if no evidence was retrieved. The receipt records expenditure, allocation, net change and closing reserve. Reserves and learning persist across trial cases within the session. Repeating the same case is a testing mechanism, not final content. Values are provisional; no currency conversion, funding caps, persistent saves or Quick Resolution enforcement yet.

## Operational days
Three prototype cases per day; the same queue repeats for testing only. Costs remain fixed during a day. Only provisions retained in submitted assessments count towards optimisation; removed steps still consume water but do not count. The daily report displays opening and closing reserve, expenditure, allocations, net change, completed cases and each provision's usage, previous cost, reduction and new cost. Settlement occurs once when opening the report; next day retains reserves and learned costs but resets daily counters and case state. Ordinary evidence access is free even at zero water. Advanced investigative processing may incur costs later. Defer Unity case and legislation authoring tools until the data model stabilises; no tool implementation yet.

## Institutional directives
A beginning-of-day briefing requires acknowledgement before case work. Quick Resolution limits retained justification steps, not reading or sentence selection. Each applied provision occupies one slot; removal frees a slot without refund, reordering is free. Applicable legislation remains inspectable at capacity, but applying another provision is disabled and the assessment model independently rejects additions. Zero-step submission remains valid. The three-slot limit and day schedule are provisional.
