# Simple Duolingo UI Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Redesign the existing BookStore MVC UI to follow the `DESIGN (2).md` style direction in a simple, classroom-friendly way.

**Architecture:** Keep the current ASP.NET Core MVC structure and CRUD logic, and restyle only the shared layout, global CSS, and book-related Razor views. The new UI should use a Duolingo-inspired light theme with rounded cards, bold green headlines, and simple action hierarchy.

**Tech Stack:** ASP.NET Core MVC, Razor Views, Bootstrap base styles, custom CSS

---

### Task 1: Restyle Shared Layout and Global Theme

**Files:**
- Modify: `BookStoreMvc/Views/Shared/_Layout.cshtml`
- Modify: `BookStoreMvc/wwwroot/css/site.css`

- [ ] **Step 1: Update the shared layout structure**
- [ ] **Step 2: Add Duolingo-inspired color and spacing tokens**
- [ ] **Step 3: Restyle header, navigation, buttons, cards, and form controls**
- [ ] **Step 4: Build to verify the shared layout still compiles**

### Task 2: Redesign Books Index

**Files:**
- Modify: `BookStoreMvc/Views/Books/Index.cshtml`

- [ ] **Step 1: Add a stronger page header with rounded primary CTA**
- [ ] **Step 2: Restyle the statistics block to match the new theme**
- [ ] **Step 3: Wrap the books table in a rounded card and improve thumbnail presentation**
- [ ] **Step 4: Build to verify the page compiles**

### Task 3: Restyle Create, Edit, Details, and Delete Pages

**Files:**
- Modify: `BookStoreMvc/Views/Books/Create.cshtml`
- Modify: `BookStoreMvc/Views/Books/Edit.cshtml`
- Modify: `BookStoreMvc/Views/Books/Details.cshtml`
- Modify: `BookStoreMvc/Views/Books/Delete.cshtml`

- [ ] **Step 1: Convert Create and Edit forms to rounded content cards**
- [ ] **Step 2: Improve spacing, labels, and action buttons**
- [ ] **Step 3: Restyle Details and Delete pages with consistent card layout**
- [ ] **Step 4: Build to verify the views compile**

### Task 4: Final Verification

**Files:**
- Modify: none

- [ ] **Step 1: Run a final build**
- [ ] **Step 2: Run the app and check the Books flow visually**
