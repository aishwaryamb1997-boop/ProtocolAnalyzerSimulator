🔍 Protocol Trigger & Filter Simulator (WPF)

A desktop simulation of a PCIe Protocol Analyzer trigger engine, built using C#, WPF, and MVVM, demonstrating how real hardware analyzers define rules, detect trigger events, capture packets, and visualize results.

This project mirrors industry-grade protocol analysis workflows used in PCIe Gen3/4/5 tools.

🚀 Key Capabilities

🔧 Rule Engine

IF / ELSE-IF trigger chains

AND / OR logical operators

Packet category & sequence-based conditions

⚙️ Trigger State Machine

Idle → Armed → Triggered → Complete

Accurate state transitions

🧠 Trigger Evaluation Engine

Real-time rule evaluation

Explicit trigger packet marking

🧺 Capture Buffer Simulation

Pre-trigger packet capture

Post-trigger packet capture

🖥️ WPF MVVM Architecture

Clean ViewModel → View mapping

Commands, converters, state binding

Production-ready UI patterns

🏗️ Architecture Overview


<img width="342" height="223" alt="image" src="https://github.com/user-attachments/assets/636ba1d4-1fd9-4e4c-b93e-735f6d7c11d7" />

🎮 Demo Walkthrough (Inputs → Outputs)
🧪 Demo Scenario: PCIe TLP Trigger
Step 1 — Define Trigger Rule

Input (Trigger Rules View):

IF

Packet Category = TLP

Operator = AND

Sequence Number > 50

📸 Screenshot: Trigger Rule Builder
<img width="1919" height="988" alt="Screenshot 2025-12-17 150149" src="https://github.com/user-attachments/assets/b2464475-5f60-4a7b-887c-6a402b160b0f" />


Step 2 — Simulate Trigger

Click Simulate Trigger

Internal packet stream generated:

Seq: 60  DLLP
Seq: 70  DLLP
Seq: 80  DLLP
Seq: 90  DLLP
Seq: 100 TLP   ← MATCH


Output:

Trigger condition satisfied at Seq = 100

Trigger packet explicitly marked

Step 3 — Trigger State Progression

Trigger State View Output:

Idle
→ Armed
→ Triggered
→ Complete


📸 Screenshot: Trigger State = Triggered
<img width="1912" height="997" alt="Screenshot 2025-12-17 150204" src="https://github.com/user-attachments/assets/84d6588d-dd5c-4506-b3d9-88c127fcba96" />


Step 4 — Packet Trace Visualization

Packet Trace View Output:

Pre-Trigger Packets (DLLP)

🔴 Trigger Packet Highlighted

Seq: 100 | TLP | [TRIGGER]


Post-Trigger Packets captured

📸 Screenshot: Packet Trace with Trigger Highlight
<img width="1919" height="998" alt="Screenshot 2025-12-17 150214" src="https://github.com/user-attachments/assets/d2881b2b-b643-4316-9427-786bf1397bd4" />


Step 5 — Timeline View

Visual marker shows exact trigger point

Aligns with packet index

📸 Screenshot: Timeline with Trigger Marker
<img width="1919" height="995" alt="Screenshot 2025-12-17 150230" src="https://github.com/user-attachments/assets/f8c7ee25-1af7-4866-ad81-b14adeb85fb1" />






🛠️ Tech Stack

Language: C#

Framework: WPF (.NET Framework)

Architecture: MVVM

UI: XAML, Converters, DataTemplates

Design Patterns:

Command Pattern

State Machine

Rule Engine

🎯 Why This Project Matters

This simulator demonstrates core internals of a real protocol analyzer:

How trigger logic is evaluated

How hardware-like capture buffers behave

How trigger state machines operate

How engineers debug PCIe traffic

It is directly relevant to:

Protocol Analyzer products

Validation & Debug tools

PCIe / SERDES software teams

Product-company desktop tools

📌 Future Enhancements

Multi-rule priority evaluation

Trigger chaining (Trigger-In / Trigger-Out)

CSV trace import

Advanced filters (DLLP types, TLP fields)

Export captured traces

Performance profiling view

👤 Author

Aishwarya M B
