# 🌐 Client IP Detection System

This repository contains a simple implementation to fetch the **real client IP address** when a user accesses an application.

---

## 🚀 Features

- Get **actual client IP address**
- Works with **proxies & load balancers**
- Supports:
  - `X-Forwarded-For`
  - `Remote IP`
- Easy to integrate

---

## 📌 Use Cases

- User tracking  
- Security logging  
- Fraud detection  
- Analytics  

---

## ⚙️ How It Works

Application client ka IP detect karne ke liye multiple sources check karti hai:

1. `X-Forwarded-For` header (proxy cases)
2. `RemoteIpAddress` (direct request)

---

## 💻 Sample Code (ASP.NET Core)

```csharp
public string GetClientIp(HttpContext context)
{
    var ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();

    if (string.IsNullOrEmpty(ipAddress))
    {
        ipAddress = context.Connection.RemoteIpAddress?.ToString();
    }
    else
    {
        ipAddress = ipAddress.Split(',').First().Trim();
    }

    return ipAddress;
}
