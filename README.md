# 🔐 InfoCollection - Encryption Toolbox

Windows Forms application that implements **8 encryption algorithms** in one interface, including a custom cipher I designed called **Taijitu**.

---

## ✨ Algorithms Included

| Cipher | Type |
|:---|:---|
| Caesar | Substitution Cipher |
| Playfair | Digraph Substitution |
| Affine | Mathematical Cipher |
| Mono-Alphabetic | Substitution Cipher |
| Poly-Alphabetic (Vigenère) | Polyalphabetic Cipher |
| Hill | Matrix-Based Cipher |
| Autokey | Self-Synchronizing Cipher |
| **Taijitu** ⭐ | **My Custom Cipher** |

---

## 🏛️ Taijitu Cipher - How It Works

### The Idea
**Taijitu** is a simple but creative encryption method I designed. It works in **two stages**:

#### Stage 1: Noise Injection
For each character in the plaintext:
- Generate a random number (0-10)
- Insert **random noise letters** before the actual character
- The noise is stored in **two separate strings** (`cipher1` and `cipher2`)

#### Stage 2: XOR Encryption
After building the noise strings, they are XORed together: