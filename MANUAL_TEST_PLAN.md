# Manual Test Plan – Smart Client Manager (CRS)

Use this checklist to record manual GUI verification and attach screenshots after running the application in Visual Studio 2022.

| Test ID | Scenario | Steps | Expected Result | Status |
| --- | --- | --- | --- | --- |
| MT-01 | Admin Login | Enter `admin` / `Admin@123` on Login screen | Opens Dashboard with Admin badge and all sidebar actions enabled | [ ] |
| MT-02 | Staff Login | Enter `staff` / `Staff@123` on Login screen | Opens Dashboard with Staff badge; Edit, Delete, and Import/Export restricted | [ ] |
| MT-03 | Invalid Login | Enter `admin` / `wrong` | Displays error message, clears password, stays on Login screen | [ ] |
| MT-04 | Register Client (Valid) | Open **Register Client**, fill valid fields, choose `Laptops & PC`, click **Register Client** | Client added, confirmation shown, next ID auto-generated | [ ] |
| MT-05 | Duplicate Client ID | Register a client with an existing Client ID (e.g., `CL-0001`) | Validation error prevents duplicate registration | [ ] |
| MT-06 | Input Validation | Submit empty fields, invalid email (`abc`), or short phone (`123`) | Displays clear validation errors | [ ] |
| MT-07 | Update Client (Admin) | Select a row in **Manage Clients**, click **Edit Selected**, change name/category, save | Record updates in `DataGridView`; Client ID remains locked | [ ] |
| MT-08 | Search Partial Name | Open **Search Clients**, select `Client Name (Partial)`, enter partial text, click **Search** | Matching rows appear in `DataGridView` with result count | [ ] |
| MT-09 | Search by Category | Select `Product Category`, pick `Games`, click **Search** | Only `Games` clients displayed | [ ] |
| MT-10 | Admin Delete + Confirmation | As Admin, select row, click **Delete Selected**, click **Yes** on confirmation dialog | Confirmation dialog shown; client removed after clicking Yes | [ ] |
| MT-11 | Staff Delete Restriction | Log in as `staff`, open **Manage Clients** | Delete/Edit disabled in GUI; service layer rejects unauthorized calls | [ ] |
| MT-12 | Print Ordered & Unordered | Open **Print Records**, test **Ordered by Client Name** then **Unordered**, click **Open Print Preview** | `PrintPreviewDialog` opens showing records in exact chosen sequence | [ ] |
| MT-13 | Encrypted CSV & JSON Save/Load | As Admin, save as CSV and JSON with password `Secret@123`, clear/restart or modify, reload with password | Encrypted files contain no readable plaintext; loading restores all records | [ ] |
| MT-14 | Wrong Password / Corrupted File | Load encrypted file with wrong password or load a plain `.txt` file | Friendly decryption/format error shown without crashing | [ ] |
