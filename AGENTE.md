```markdown
# Clean Code Guidelines for Game Development (Runebones)

This document establishes the official engineering standards, architecture rules, and code style definitions for the *Runebones* project. As a solo development endeavor, strict adherence to these principles guarantees that the codebase remains scalable, modular, highly readable, and maintainable over time.

---

## 1. Strict English Mandate

* **Rule:** Every single element within the codebase **must** be written in English.
* **Scope:** This encompasses class names, methods, variables, interface definitions, technical documentation, structural folders, namespaces, logs, and context-specific code comments.
* **Rationale:** Standardizing in English eliminates linguistic friction, ensures seamless integration with native Engine APIs, third-party libraries (Asset Store, OpenUPM, NuGet), and guarantees the project is architecture-ready for potential team scaling or publisher source-code reviews.

---

## 2. Core Architectural Principles

### Single Responsibility Principle (SRP)
* Each class and method must have **one, and only one, reason to change**.
* *Application:* A `PlayerController` is responsible exclusively for processing user inputs and orchestrating states. It must **never** calculate damage reductions, trigger audio clips, or directly update UI components. These actions must be delegated to specialized components like `PlayerHealth`, `PlayerAudio`, or `PlayerUIManager`.

### Separation of Concerns (SoC)
* Decouple data, input, physics, and rendering logic. 
* Avoid tight coupling by utilizing events, interfaces, or crisp public APIs to handle communication between independent subsystems.

### Keep It Simple, Stupid (KISS)
* Do not over-engineer solutions for hypothetical features. Write the cleanest, most performant code that solves the current problem. Refactor when scope dictates, not before.

---

## 3. Naming Conventions & Code Style

### Classes and Scripts
* Use **PascalCase** (e.g., `PlayerController`, `InventoryManager`, `SaveSystem`).
* Names must be descriptive nouns that explicitly state the class’s purpose.

### Methods and Functions
* Use **PascalCase** (Unity/C#) or **snake_case** (Godot/GDScript).
* Must always begin with an active **verb** (e.g., `CalculateVelocity()`, `TakeDamage()`, `ApplyGravityModifier()`).

### Variables and Fields
* **Public/Serialized Fields:** Use **camelCase** (e.g., `movementSpeed`, `jumpForce`). Organize them in the Inspector using metadata tags (e.g., `[Header("...")]` or `[SerializeField]`).
* **Private/Protected Fields:** Prefix with an underscore using **_camelCase** (e.g., `_rigidbody`, `_currentHealth`).
* **Constants / Readonly:** Use **UPPER_CASE** with underscores (e.g., `MAX_HEALTH_LIMIT`, `GRAVITY_CONSTANT`).
* **Booleans:** Must always utilize descriptive prefixes indicating state, such as `is`, `has`, or `can` (e.g., `isGrounded`, `hasRequiredKey`, `canDoubleJump`).

---

## 4. Anti-Patterns & Optimization Guardrails

### Eliminate God Objects
* If any controller or manager file exceeds 300–400 lines of code, it is a critical indicator of bloat. Break the logic down into small, atomic sub-components or utility classes immediately.

### Zero Magic Numbers
* Hardcoded numeric literals within calculations are strictly banned.
* *Wrong:* `velocity.y += 9.81f * 0.75f;`
* *Right:* Encapsulate variables explicitly at the top of the script: `private const float GRAVITY_SCALE_MODIFIER = 0.75f;`

### Cache Component References
* Lookup calls such as `GetComponent<T>()` or `get_node()` are highly expensive operations. They must **never** be executed inside iterative loops or lifecycle update loops (`Update`, `FixedUpdate`, `_process`). Cache all structural dependencies during initialization stages (`Awake`, `Start`, or `_ready`).

### Intentional Commenting
* Code should be self-documenting through pristine naming conventions. Avoid comments that explain *what* the code is doing.
* *Rule:* Use comments exclusively to document *why* a highly specific, unconventional, or deeply optimized technical decision was made.

---

## 5. Reference Implementation

### ❌ Non-Compliant Architecture (Violates Clean Code & English Mandate)
```csharp
using UnityEngine;

// Violations: Poor naming, missing encapsulations, inline components, non-English names
public class player_vida : MonoBehaviour {
    public float vidaAtual = 100f; // Violation: Non-English variable
    
    void Update() {
        // Violation: GetComponent running inside Update loop
        if(GetComponent<BoxCollider2D>().IsTouchingLayers(8)) {
            vidaAtual -= 10f; // Violation: Magic number & wrong architecture split
        }
    }
}