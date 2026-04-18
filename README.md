🌐 Client IP Detection Application

This repository contains a simple implementation to retrieve the real client IP address whenever a user accesses an application. It is useful for logging, security, analytics, and auditing purposes.

🚀 Features
Detects client’s real IP address
Handles proxy scenarios (e.g., load balancers, reverse proxies)
Supports extraction from headers like:
X-Forwarded-For
Remote IP
Lightweight and easy to integrate into any application
📌 Use Cases
User activity tracking
Security logging & auditing
Geo-location services
Preventing fraud or suspicious access
⚙️ How It Works

When a client sends a request to the server, the application checks multiple sources to determine the real IP address:

X-Forwarded-For Header (if behind proxy)
Remote IP Address (direct connection)

The system ensures that even if the application is behind a proxy or load balancer, the correct client IP is captured.
