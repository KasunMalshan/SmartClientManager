-- Smart Client Manager (CRS) - 20 Sample Client Records
-- Run this script in phpMyAdmin (SQL tab) or MySQL Workbench after schema.sql / app startup.

USE smart_client_manager;

INSERT IGNORE INTO clients
    (client_id, client_name, address, phone_number, email, category, registered_at, updated_at)
VALUES
    ('CL-0001', 'Zara Fernando', '42 Galle Road, Colombo 03', '+94 77 234 5678', 'zara.fernando@example.com', 'Software', NOW(), NOW()),
    ('CL-0002', 'Apex Tech Solutions', '118 Union Place, Colombo 02', '+94 11 269 8844', 'procurement@apextech.lk', 'Laptops & PC', NOW(), NOW()),
    ('CL-0003', 'Aaron Perera', '15 Temple Road, Kandy', '+94 71 456 7890', 'aaron.perera@example.com', 'Games', NOW(), NOW()),
    ('CL-0004', 'Beacon Office Supplies', '88 Negombo Road, Wattala', '+94 11 293 1122', 'orders@beaconoffice.lk', 'Office Tools', NOW(), NOW()),
    ('CL-0005', 'Nadia Silva', '205 High Level Road, Nugegoda', '+94 76 890 1234', 'nadia.silva@example.com', 'Accessories', NOW(), NOW()),
    ('CL-0006', 'Ceylon Cloud Systems', '74 Horton Place, Colombo 07', '+94 11 268 4500', 'billing@ceyloncloud.lk', 'Software', NOW(), NOW()),
    ('CL-0007', 'Dinesh Rajapaksha', '31 Peradeniya Road, Kandy', '+94 77 612 3498', 'dinesh.raj@example.com', 'Laptops & PC', NOW(), NOW()),
    ('CL-0008', 'PixelPlay Arena', '12 Marine Drive, Wellawatte', '+94 75 334 9981', 'admin@pixelplay.lk', 'Games', NOW(), NOW()),
    ('CL-0009', 'Kavindi Jayasinghe', '67 Lake Road, Maharagama', '+94 71 802 4411', 'kavindi.j@example.com', 'Office Tools', NOW(), NOW()),
    ('CL-0010', 'Metro Gadgets Hub', '190 Kandy Road, Kadawatha', '+94 11 292 7700', 'sales@metrogadgets.lk', 'Accessories', NOW(), NOW()),
    ('CL-0011', 'Harsha Wickramasinghe', '9 Station Road, Matara', '+94 77 509 1188', 'harsha.w@example.com', 'Software', NOW(), NOW()),
    ('CL-0012', 'Lanka Workstation Co', '230 Duplication Road, Colombo 04', '+94 11 258 3310', 'it@lankaworkstation.lk', 'Laptops & PC', NOW(), NOW()),
    ('CL-0013', 'Tharindu Bandara', '54 Kurunegala Road, Dambulla', '+94 76 411 2299', 'tharindu.b@example.com', 'Games', NOW(), NOW()),
    ('CL-0014', 'Vertex Stationery Ltd', '14 Reid Avenue, Colombo 07', '+94 11 267 9021', 'supply@vertexstat.lk', 'Office Tools', NOW(), NOW()),
    ('CL-0015', 'Ishara Senanayake', '102 Parliament Road, Battaramulla', '+94 77 944 6620', 'ishara.s@example.com', 'Accessories', NOW(), NOW()),
    ('CL-0016', 'NovaSoft Innovations', '55 Baseline Road, Colombo 09', '+94 11 269 1200', 'contact@novasoft.lk', 'Software', NOW(), NOW()),
    ('CL-0017', 'Ruwantha Gunawardena', '78 Main Street, Galle', '+94 71 390 7744', 'ruwantha.g@example.com', 'Laptops & PC', NOW(), NOW()),
    ('CL-0018', 'Vortex Esports Club', '29 Nawala Road, Rajagiriya', '+94 75 771 5500', 'team@vortexesports.lk', 'Games', NOW(), NOW()),
    ('CL-0019', 'Dilshan Ekanayake', '163 Negombo Road, Ja-Ela', '+94 77 320 8877', 'dilshan.e@example.com', 'Office Tools', NOW(), NOW()),
    ('CL-0020', 'Aurora Peripherals', '81 Ward Place, Colombo 07', '+94 11 268 9944', 'hello@auroraperipherals.lk', 'Accessories', NOW(), NOW());
