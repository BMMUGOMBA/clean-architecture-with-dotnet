# Project Renoir - Acceptance Criteria

## AC-001: Administrator Creates Product

Given an authenticated administrator
When valid product information is submitted
Then the product shall be created.

## AC-002: Unauthorized Product Creation

Given an authenticated viewer
When the viewer attempts to create a product
Then the operation shall be rejected.

## AC-003: Create Release Note

Given an existing product and an authorized user
When valid release information is submitted
Then a release note shall be created for that product.

## AC-004: Add Release Note Item

Given an existing release note and edit permission
When valid item information is submitted
Then the item shall be added to the release note.

## AC-005: View Unauthorized Product

Given an authenticated user without product access
When the user requests restricted product information
Then the system shall deny access.