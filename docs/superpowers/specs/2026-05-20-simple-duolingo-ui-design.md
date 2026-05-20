# Simple Duolingo UI Design

**Goal:** Restyle the existing BookStore MVC pages to follow the layout and color direction from `DESIGN (2).md` in a simple, lightweight way.

## Scope

This redesign keeps the current MVC structure and database logic unchanged. The work only updates presentation:
- shared layout
- page styling
- book list page
- book form pages
- details and delete pages

The design should feel playful, rounded, bright, and airy, but still simple enough for a classroom CRUD sample.

## Visual Direction

The design will borrow these key traits from the reference:
- white background and generous spacing
- bright green primary accent
- sky-blue secondary links and actions
- rounded buttons, inputs, cards, and image corners
- bold, friendly headings
- flat card surfaces with minimal depth except for primary buttons

## Color Tokens

- primary green: `#58cc02`
- green shadow: `#3f8f01`
- sky blue: `#1cb0f6`
- white: `#ffffff`
- border gray: `#e5e5e5`
- body text: `#3c3c3c`
- secondary text: `#777777`
- light green tint: `#d7ffb8`

## Page Structure

### Shared Layout
- simple white header
- brand text highlighted in green
- rounded navigation links
- centered page container with wider breathing room

### Books Index
- green headline near the top
- primary rounded action button for creating books
- small statistics card aligned near the top-left
- books list inside a rounded white card
- book covers shown as thumbnails

### Create/Edit
- rounded form card
- rounded inputs and file upload field
- green save/update button with bottom shadow
- clear spacing between fields

### Details/Delete
- rounded content card
- prominent book image
- simple action buttons matching the new system

## Constraints

- keep the UI simple
- do not add large illustrations
- do not restructure routing or controllers
- do not introduce new frontend libraries

## Success Criteria

The redesign is complete when:
- the site visually follows the reference color/style direction
- the books page feels noticeably cleaner and more playful
- forms and cards use a consistent rounded visual system
- the app still builds and the existing CRUD flow remains intact
