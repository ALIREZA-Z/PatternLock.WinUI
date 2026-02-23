# 🔐 PatternLock.WinUI

Secure Android-style Pattern Lock control for **WinUI 3** applications.

A reusable, production-ready 3x3 pattern lock component with secure hashing, auto-skip logic, lockout handling, and clean event-based integration.

---

## ✨ Features

- ✅ 3x3 Android-style pattern lock
- ✅ Mouse / touch input support
- ✅ Auto-connect skipped dots (Android behavior)
- ✅ Real-time trailing line
- ✅ SHA256 pattern hashing
- ✅ Constant-time comparison (prevents timing attacks)
- ✅ Lockout after failed attempts
- ✅ Clean reusable UserControl
- ✅ .NET 8 / WinUI 3 compatible

---

## 📦 Installation

### From NuGet

```powershell
Install-Package PatternLock.WinUI
```

or via .NET CLI:

```bash
dotnet add package PatternLock.WinUI
```

---

## 🚀 Quick Start

### 1️⃣ Add namespace

```xml
xmlns:pattern="using:PatternLock.WinUI.Controls"
```

### 2️⃣ Add control

```xml
<pattern:PatternLockControl
    x:Name="LockControl"
    PatternCompleted="LockControl_PatternCompleted"/>
```

### 3️⃣ Handle pattern event

```csharp
private string _storedHash =
    PatternHasher.HashPattern("0-1-2-5-8");

private void LockControl_PatternCompleted(object sender, string pattern)
{
    var hash = PatternHasher.HashPattern(pattern);

    if (PatternHasher.ConstantTimeEquals(hash, _storedHash))
    {
        // Access granted
    }
    else
    {
        LockControl.Reset();
    }
}
```

---

## 🔐 Security Model

This control NEVER stores raw patterns.

Recommended usage:

- Store only hashed patterns
- Use salted hashing in production
- Protect stored hash with DPAPI or Windows Hello
- Implement attempt throttling

Hashing utility included:

```csharp
PatternHasher.HashPattern(string pattern)
PatternHasher.ConstantTimeEquals(string a, string b)
```

---

## 🏗 Project Structure

```
PatternLock.WinUI
│
├── Controls
│   ├── PatternLockControl.xaml
│   └── PatternLockControl.xaml.cs
│
├── Security
│   └── PatternHasher.cs
│
└── PatternLock.WinUI.csproj
```

---

## 🧪 Testing

Recommended workflow before publishing:

- Add a WinUI Test App project
- Add project reference
- Test control behavior in Release mode
- Optionally create unit tests for hashing logic

---

## 📋 Requirements

- .NET 8.0+
- Windows 10 (19041+) or later
- WinUI 3

---

## 📄 License

MIT License

---

## 🤝 Contributing

Pull requests are welcome.

If you find a bug or security issue, please open an issue.

