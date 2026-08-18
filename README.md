
#### For macOS / Linux (Terminal):
```bash
cat << 'EOF' > README.md
# DocuTrack Pro 📄✨

> An **iPhoto-inspired Document Tracking System** built with **Blazor WebAssembly (.NET 8)**, **Tailwind CSS**, and **Browser LocalStorage / JSON & XML File Stores**.

## 🌟 Overview
DocuTrack Pro brings the visual layout and timeline grouping of Apple's iPhoto to enterprise document lifecycle management.

## 🛡️ Role & Permission Matrix
| Role | Upload Docs | Submit for Review | Approve / Reject | Manage Users | Export JSON/XML |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Admin** | ✅ | ✅ | ✅ | ✅ | ✅ |
| **Manager** | ✅ | ✅ | ✅ | ❌ | ✅ |
| **Editor** | ✅ | ✅ | ❌ | ❌ | ✅ |
| **Viewer** | ❌ | ❌ | ❌ | ❌ | ✅ |

## 🚀 Run Locally
```bash
dotnet watch
