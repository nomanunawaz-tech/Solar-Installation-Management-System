-- MySQL dump 10.13  Distrib 8.0.45, for Win64 (x86_64)
--
-- Host: localhost    Database: sims
-- ------------------------------------------------------
-- Server version	8.0.45

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `customer`
--

DROP TABLE IF EXISTS `customer`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `customer` (
  `customer_id` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `cnic` varchar(15) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Pakistani CNIC format: 12345-1234567-1',
  `email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `phone` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `address` text COLLATE utf8mb4_unicode_ci,
  `city` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `status` enum('Lead','Prospect','Customer','Inactive') COLLATE utf8mb4_unicode_ci DEFAULT 'Lead',
  `lead_source` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Referral, Website, Walk-in, etc.',
  `converted_to_customer_date` date DEFAULT NULL,
  `created_by` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`customer_id`),
  UNIQUE KEY `cnic` (`cnic`),
  KEY `created_by` (`created_by`),
  KEY `idx_customer_status` (`status`),
  KEY `idx_customer_cnic` (`cnic`),
  KEY `idx_customer_phone` (`phone`),
  KEY `idx_customer_created_status` (`created_at`,`status`),
  CONSTRAINT `customer_ibfk_1` FOREIGN KEY (`created_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `customer`
--

LOCK TABLES `customer` WRITE;
/*!40000 ALTER TABLE `customer` DISABLE KEYS */;
/*!40000 ALTER TABLE `customer` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `energy_reading`
--

DROP TABLE IF EXISTS `energy_reading`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `energy_reading` (
  `reading_id` bigint NOT NULL AUTO_INCREMENT,
  `installation_id` int NOT NULL,
  `reading_date` date NOT NULL,
  `period_start` datetime NOT NULL,
  `period_end` datetime NOT NULL,
  `kwh_generated` decimal(10,2) NOT NULL COMMENT 'Energy produced by solar panels',
  `kwh_consumed` decimal(10,2) DEFAULT NULL COMMENT 'Energy consumed by property',
  `kwh_exported` decimal(10,2) DEFAULT NULL COMMENT 'Energy fed back to grid',
  `kwh_imported` decimal(10,2) DEFAULT NULL COMMENT 'Energy drawn from grid',
  `reading_source` enum('Manual','Automated Meter','Estimated') COLLATE utf8mb4_unicode_ci DEFAULT 'Manual',
  `notes` text COLLATE utf8mb4_unicode_ci,
  `recorded_by` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`reading_id`),
  KEY `recorded_by` (`recorded_by`),
  KEY `idx_energy_reading_installation` (`installation_id`),
  KEY `idx_energy_reading_date` (`reading_date`),
  KEY `idx_energy_reading_period` (`period_start`,`period_end`),
  KEY `idx_energy_reading_installation_date_range` (`installation_id`,`reading_date`,`kwh_generated`),
  CONSTRAINT `energy_reading_ibfk_1` FOREIGN KEY (`installation_id`) REFERENCES `installation` (`installation_id`) ON DELETE CASCADE,
  CONSTRAINT `energy_reading_ibfk_2` FOREIGN KEY (`recorded_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `energy_reading`
--

LOCK TABLES `energy_reading` WRITE;
/*!40000 ALTER TABLE `energy_reading` DISABLE KEYS */;
/*!40000 ALTER TABLE `energy_reading` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `inspection`
--

DROP TABLE IF EXISTS `inspection`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inspection` (
  `inspection_id` int NOT NULL AUTO_INCREMENT,
  `installation_id` int NOT NULL,
  `technician_id` int NOT NULL,
  `inspection_date` date NOT NULL,
  `inspection_type` enum('Pre-Installation','Mid-Installation','Final','Post-Installation','Maintenance') COLLATE utf8mb4_unicode_ci NOT NULL,
  `result` enum('Pass','Fail','Conditional Pass') COLLATE utf8mb4_unicode_ci NOT NULL,
  `findings` text COLLATE utf8mb4_unicode_ci,
  `recommendations` text COLLATE utf8mb4_unicode_ci,
  `next_inspection_due` date DEFAULT NULL,
  `sign_off_date` date DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`inspection_id`),
  KEY `idx_inspection_installation` (`installation_id`),
  KEY `idx_inspection_technician` (`technician_id`),
  KEY `idx_inspection_date` (`inspection_date`),
  CONSTRAINT `inspection_ibfk_1` FOREIGN KEY (`installation_id`) REFERENCES `installation` (`installation_id`) ON DELETE CASCADE,
  CONSTRAINT `inspection_ibfk_2` FOREIGN KEY (`technician_id`) REFERENCES `technician` (`technician_id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `inspection`
--

LOCK TABLES `inspection` WRITE;
/*!40000 ALTER TABLE `inspection` DISABLE KEYS */;
/*!40000 ALTER TABLE `inspection` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `installation`
--

DROP TABLE IF EXISTS `installation`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `installation` (
  `installation_id` int NOT NULL AUTO_INCREMENT,
  `project_number` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'e.g., PROJ-2025-001',
  `customer_id` int NOT NULL,
  `property_id` int NOT NULL,
  `quotation_id` int DEFAULT NULL,
  `system_capacity_kw` decimal(8,2) NOT NULL,
  `total_cost` decimal(12,2) NOT NULL,
  `status` enum('Planned','Site Survey','Material Delivery','Mounting','Wiring','Inverter Setup','Testing','Completed','On Hold','Cancelled') COLLATE utf8mb4_unicode_ci DEFAULT 'Planned',
  `start_date` date DEFAULT NULL,
  `estimated_completion_date` date DEFAULT NULL,
  `actual_completion_date` date DEFAULT NULL,
  `warranty_expiry_date` date DEFAULT NULL,
  `notes` text COLLATE utf8mb4_unicode_ci,
  `created_by` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`installation_id`),
  UNIQUE KEY `project_number` (`project_number`),
  KEY `quotation_id` (`quotation_id`),
  KEY `created_by` (`created_by`),
  KEY `idx_installation_customer` (`customer_id`),
  KEY `idx_installation_property` (`property_id`),
  KEY `idx_installation_status` (`status`),
  KEY `idx_installation_project_number` (`project_number`),
  KEY `idx_installation_customer_status` (`customer_id`,`status`),
  KEY `idx_installation_completion` (`status`,`actual_completion_date`),
  CONSTRAINT `installation_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customer` (`customer_id`) ON DELETE RESTRICT,
  CONSTRAINT `installation_ibfk_2` FOREIGN KEY (`property_id`) REFERENCES `property` (`property_id`) ON DELETE RESTRICT,
  CONSTRAINT `installation_ibfk_3` FOREIGN KEY (`quotation_id`) REFERENCES `quotation` (`quotation_id`) ON DELETE SET NULL,
  CONSTRAINT `installation_ibfk_4` FOREIGN KEY (`created_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `installation`
--

LOCK TABLES `installation` WRITE;
/*!40000 ALTER TABLE `installation` DISABLE KEYS */;
/*!40000 ALTER TABLE `installation` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `installation_item`
--

DROP TABLE IF EXISTS `installation_item`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `installation_item` (
  `item_id` int NOT NULL AUTO_INCREMENT,
  `installation_id` int NOT NULL,
  `product_id` int NOT NULL,
  `quantity` int NOT NULL,
  `serial_numbers` text COLLATE utf8mb4_unicode_ci COMMENT 'Comma-separated or JSON array of serial numbers',
  `unit_price` decimal(12,2) NOT NULL,
  `total_price` decimal(12,2) NOT NULL,
  `allocated_date` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`item_id`),
  KEY `idx_installation_item_installation` (`installation_id`),
  KEY `idx_installation_item_product` (`product_id`),
  CONSTRAINT `installation_item_ibfk_1` FOREIGN KEY (`installation_id`) REFERENCES `installation` (`installation_id`) ON DELETE CASCADE,
  CONSTRAINT `installation_item_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `product_catalogue` (`product_id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `installation_item`
--

LOCK TABLES `installation_item` WRITE;
/*!40000 ALTER TABLE `installation_item` DISABLE KEYS */;
/*!40000 ALTER TABLE `installation_item` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `invoice`
--

DROP TABLE IF EXISTS `invoice`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `invoice` (
  `invoice_id` int NOT NULL AUTO_INCREMENT,
  `invoice_number` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'e.g., INV-2025-001',
  `customer_id` int NOT NULL,
  `installation_id` int DEFAULT NULL,
  `quotation_id` int DEFAULT NULL,
  `invoice_date` date NOT NULL,
  `due_date` date NOT NULL,
  `subtotal` decimal(12,2) NOT NULL,
  `tax_amount` decimal(12,2) DEFAULT '0.00',
  `discount_amount` decimal(12,2) DEFAULT '0.00',
  `total_amount` decimal(12,2) NOT NULL,
  `amount_paid` decimal(12,2) DEFAULT '0.00',
  `balance_due` decimal(12,2) NOT NULL,
  `status` enum('Draft','Sent','Partially Paid','Paid','Overdue','Cancelled') COLLATE utf8mb4_unicode_ci DEFAULT 'Draft',
  `payment_terms` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'e.g., 30% Advance, 40% Mid-Project, 30% Completion',
  `notes` text COLLATE utf8mb4_unicode_ci,
  `issued_by` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`invoice_id`),
  UNIQUE KEY `invoice_number` (`invoice_number`),
  KEY `installation_id` (`installation_id`),
  KEY `quotation_id` (`quotation_id`),
  KEY `issued_by` (`issued_by`),
  KEY `idx_invoice_customer` (`customer_id`),
  KEY `idx_invoice_status` (`status`),
  KEY `idx_invoice_due_date` (`due_date`),
  KEY `idx_invoice_number` (`invoice_number`),
  KEY `idx_invoice_customer_status` (`customer_id`,`status`),
  KEY `idx_invoice_month` (`invoice_date`),
  CONSTRAINT `invoice_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customer` (`customer_id`) ON DELETE RESTRICT,
  CONSTRAINT `invoice_ibfk_2` FOREIGN KEY (`installation_id`) REFERENCES `installation` (`installation_id`) ON DELETE SET NULL,
  CONSTRAINT `invoice_ibfk_3` FOREIGN KEY (`quotation_id`) REFERENCES `quotation` (`quotation_id`) ON DELETE SET NULL,
  CONSTRAINT `invoice_ibfk_4` FOREIGN KEY (`issued_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `invoice`
--

LOCK TABLES `invoice` WRITE;
/*!40000 ALTER TABLE `invoice` DISABLE KEYS */;
/*!40000 ALTER TABLE `invoice` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `maintenance_request`
--

DROP TABLE IF EXISTS `maintenance_request`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `maintenance_request` (
  `request_id` int NOT NULL AUTO_INCREMENT,
  `request_number` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'e.g., MR-2025-001',
  `installation_id` int NOT NULL,
  `customer_id` int NOT NULL,
  `technician_id` int DEFAULT NULL,
  `request_date` date NOT NULL,
  `issue_category` enum('Panel Fault','Inverter Issue','Wiring Problem','Battery Issue','Monitoring System','Other') COLLATE utf8mb4_unicode_ci NOT NULL,
  `issue_description` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `priority` enum('Low','Medium','High','Critical') COLLATE utf8mb4_unicode_ci DEFAULT 'Medium',
  `status` enum('Open','Assigned','In Progress','Resolved','Closed','Cancelled') COLLATE utf8mb4_unicode_ci DEFAULT 'Open',
  `scheduled_visit_date` date DEFAULT NULL,
  `resolution_date` date DEFAULT NULL,
  `resolution_notes` text COLLATE utf8mb4_unicode_ci,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`request_id`),
  UNIQUE KEY `request_number` (`request_number`),
  KEY `idx_maintenance_installation` (`installation_id`),
  KEY `idx_maintenance_customer` (`customer_id`),
  KEY `idx_maintenance_status` (`status`),
  KEY `idx_maintenance_technician` (`technician_id`),
  CONSTRAINT `maintenance_request_ibfk_1` FOREIGN KEY (`installation_id`) REFERENCES `installation` (`installation_id`) ON DELETE CASCADE,
  CONSTRAINT `maintenance_request_ibfk_2` FOREIGN KEY (`customer_id`) REFERENCES `customer` (`customer_id`) ON DELETE RESTRICT,
  CONSTRAINT `maintenance_request_ibfk_3` FOREIGN KEY (`technician_id`) REFERENCES `technician` (`technician_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `maintenance_request`
--

LOCK TABLES `maintenance_request` WRITE;
/*!40000 ALTER TABLE `maintenance_request` DISABLE KEYS */;
/*!40000 ALTER TABLE `maintenance_request` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `notification_log`
--

DROP TABLE IF EXISTS `notification_log`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `notification_log` (
  `notification_id` bigint NOT NULL AUTO_INCREMENT,
  `notification_type` enum('Project Status','Payment Reminder','Low Stock Alert','Invoice Sent','Maintenance Scheduled','System Alert') COLLATE utf8mb4_unicode_ci NOT NULL,
  `recipient_email` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `recipient_name` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `subject` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `message_body` text COLLATE utf8mb4_unicode_ci,
  `delivery_status` enum('Pending','Sent','Failed','Bounced') COLLATE utf8mb4_unicode_ci DEFAULT 'Pending',
  `sent_at` datetime DEFAULT NULL,
  `error_message` text COLLATE utf8mb4_unicode_ci,
  `related_entity_type` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'installation, invoice, work_order, etc.',
  `related_entity_id` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`notification_id`),
  KEY `idx_notification_type` (`notification_type`),
  KEY `idx_notification_status` (`delivery_status`),
  KEY `idx_notification_sent_at` (`sent_at`),
  KEY `idx_notification_recipient` (`recipient_email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `notification_log`
--

LOCK TABLES `notification_log` WRITE;
/*!40000 ALTER TABLE `notification_log` DISABLE KEYS */;
/*!40000 ALTER TABLE `notification_log` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `payment`
--

DROP TABLE IF EXISTS `payment`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `payment` (
  `payment_id` int NOT NULL AUTO_INCREMENT,
  `invoice_id` int NOT NULL,
  `payment_date` date NOT NULL,
  `amount` decimal(12,2) NOT NULL,
  `payment_method` enum('Cash','Bank Transfer','Cheque','Online','Credit Card') COLLATE utf8mb4_unicode_ci NOT NULL,
  `transaction_reference` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Bank reference or cheque number',
  `payment_milestone` enum('Advance','Mid-Project','Final','Other') COLLATE utf8mb4_unicode_ci DEFAULT 'Other',
  `notes` text COLLATE utf8mb4_unicode_ci,
  `recorded_by` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`payment_id`),
  KEY `recorded_by` (`recorded_by`),
  KEY `idx_payment_invoice` (`invoice_id`),
  KEY `idx_payment_date` (`payment_date`),
  KEY `idx_payment_method` (`payment_method`),
  KEY `idx_payment_invoice_date` (`invoice_id`,`payment_date`),
  CONSTRAINT `payment_ibfk_1` FOREIGN KEY (`invoice_id`) REFERENCES `invoice` (`invoice_id`) ON DELETE RESTRICT,
  CONSTRAINT `payment_ibfk_2` FOREIGN KEY (`recorded_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `payment`
--

LOCK TABLES `payment` WRITE;
/*!40000 ALTER TABLE `payment` DISABLE KEYS */;
/*!40000 ALTER TABLE `payment` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `permit`
--

DROP TABLE IF EXISTS `permit`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `permit` (
  `permit_id` int NOT NULL AUTO_INCREMENT,
  `installation_id` int NOT NULL,
  `permit_type` enum('Building Permit','Electrical Permit','Utility Interconnection','Environmental Clearance') COLLATE utf8mb4_unicode_ci NOT NULL,
  `authority` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'e.g., WAPDA, LESCO, Municipal Authority',
  `permit_number` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `application_date` date DEFAULT NULL,
  `approval_date` date DEFAULT NULL,
  `expiry_date` date DEFAULT NULL,
  `status` enum('Pending','Approved','Rejected','Expired') COLLATE utf8mb4_unicode_ci DEFAULT 'Pending',
  `notes` text COLLATE utf8mb4_unicode_ci,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`permit_id`),
  UNIQUE KEY `permit_number` (`permit_number`),
  KEY `idx_permit_installation` (`installation_id`),
  KEY `idx_permit_status` (`status`),
  CONSTRAINT `permit_ibfk_1` FOREIGN KEY (`installation_id`) REFERENCES `installation` (`installation_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `permit`
--

LOCK TABLES `permit` WRITE;
/*!40000 ALTER TABLE `permit` DISABLE KEYS */;
/*!40000 ALTER TABLE `permit` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `product_catalogue`
--

DROP TABLE IF EXISTS `product_catalogue`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `product_catalogue` (
  `product_id` int NOT NULL AUTO_INCREMENT,
  `supplier_id` int DEFAULT NULL,
  `product_name` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `category` enum('Solar Panel','Inverter','Battery','Mounting Structure','Cable','Other') COLLATE utf8mb4_unicode_ci NOT NULL,
  `manufacturer` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `model` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `specifications` text COLLATE utf8mb4_unicode_ci COMMENT 'JSON or detailed specs',
  `unit_price` decimal(12,2) NOT NULL,
  `currency` varchar(3) COLLATE utf8mb4_unicode_ci DEFAULT 'PKR',
  `stock_quantity` int DEFAULT '0',
  `minimum_stock_level` int DEFAULT '10',
  `unit` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT 'piece' COMMENT 'piece, meter, kg, etc.',
  `warranty_period` int DEFAULT NULL COMMENT 'Warranty in months',
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`product_id`),
  KEY `idx_product_category` (`category`),
  KEY `idx_product_stock` (`stock_quantity`),
  KEY `idx_product_supplier` (`supplier_id`),
  CONSTRAINT `product_catalogue_ibfk_1` FOREIGN KEY (`supplier_id`) REFERENCES `supplier` (`supplier_id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `product_catalogue`
--

LOCK TABLES `product_catalogue` WRITE;
/*!40000 ALTER TABLE `product_catalogue` DISABLE KEYS */;
INSERT INTO `product_catalogue` VALUES (1,1,'JA Solar 550W Mono PERC','Solar Panel','JA Solar','JAM72S30-550/MR',NULL,25000.00,'PKR',100,20,'piece',NULL,1,'2026-06-04 22:13:37','2026-06-04 22:13:37'),(2,2,'Huawei SUN2000-8KTL-M1','Inverter','Huawei','SUN2000-8KTL',NULL,180000.00,'PKR',15,5,'piece',NULL,1,'2026-06-04 22:13:37','2026-06-04 22:13:37'),(3,2,'Huawei LUNA2000-10-S0','Battery','Huawei','LUNA2000-10KWH',NULL,450000.00,'PKR',10,3,'piece',NULL,1,'2026-06-04 22:13:37','2026-06-04 22:13:37'),(4,3,'Canadian Solar 545W HiKu6','Solar Panel','Canadian Solar','CS6W-545MS',NULL,24500.00,'PKR',80,20,'piece',NULL,1,'2026-06-04 22:13:37','2026-06-04 22:13:37');
/*!40000 ALTER TABLE `product_catalogue` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `property`
--

DROP TABLE IF EXISTS `property`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `property` (
  `property_id` int NOT NULL AUTO_INCREMENT,
  `customer_id` int NOT NULL,
  `property_name` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'e.g., Main Residence, Factory Building',
  `address` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `city` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `latitude` decimal(10,8) DEFAULT NULL COMMENT 'GPS coordinates for site mapping',
  `longitude` decimal(11,8) DEFAULT NULL,
  `roof_type` enum('Flat','Sloped','Metal','Concrete','Tile') COLLATE utf8mb4_unicode_ci NOT NULL,
  `roof_area` decimal(10,2) NOT NULL COMMENT 'Square feet',
  `shading_analysis` text COLLATE utf8mb4_unicode_ci COMMENT 'Notes on shading issues',
  `grid_connection_type` enum('On-Grid','Off-Grid','Hybrid') COLLATE utf8mb4_unicode_ci NOT NULL,
  `monthly_electricity_usage` decimal(10,2) DEFAULT NULL COMMENT 'kWh per month',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`property_id`),
  KEY `idx_property_customer` (`customer_id`),
  KEY `idx_property_city` (`city`),
  CONSTRAINT `property_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customer` (`customer_id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `property`
--

LOCK TABLES `property` WRITE;
/*!40000 ALTER TABLE `property` DISABLE KEYS */;
/*!40000 ALTER TABLE `property` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `purchase_order`
--

DROP TABLE IF EXISTS `purchase_order`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `purchase_order` (
  `po_id` int NOT NULL AUTO_INCREMENT,
  `po_number` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'e.g., PO-2025-001',
  `supplier_id` int NOT NULL,
  `order_date` date NOT NULL,
  `expected_delivery_date` date DEFAULT NULL,
  `actual_delivery_date` date DEFAULT NULL,
  `status` enum('Draft','Sent','Confirmed','Partially Delivered','Delivered','Cancelled') COLLATE utf8mb4_unicode_ci DEFAULT 'Draft',
  `total_amount` decimal(12,2) NOT NULL,
  `notes` text COLLATE utf8mb4_unicode_ci,
  `created_by` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`po_id`),
  UNIQUE KEY `po_number` (`po_number`),
  KEY `created_by` (`created_by`),
  KEY `idx_po_supplier` (`supplier_id`),
  KEY `idx_po_status` (`status`),
  KEY `idx_po_number` (`po_number`),
  CONSTRAINT `purchase_order_ibfk_1` FOREIGN KEY (`supplier_id`) REFERENCES `supplier` (`supplier_id`) ON DELETE RESTRICT,
  CONSTRAINT `purchase_order_ibfk_2` FOREIGN KEY (`created_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `purchase_order`
--

LOCK TABLES `purchase_order` WRITE;
/*!40000 ALTER TABLE `purchase_order` DISABLE KEYS */;
/*!40000 ALTER TABLE `purchase_order` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `purchase_order_item`
--

DROP TABLE IF EXISTS `purchase_order_item`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `purchase_order_item` (
  `po_item_id` int NOT NULL AUTO_INCREMENT,
  `po_id` int NOT NULL,
  `product_id` int NOT NULL,
  `quantity` int NOT NULL,
  `unit_price` decimal(12,2) NOT NULL,
  `total_price` decimal(12,2) NOT NULL,
  `received_quantity` int DEFAULT '0',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`po_item_id`),
  KEY `idx_po_item_po` (`po_id`),
  KEY `idx_po_item_product` (`product_id`),
  CONSTRAINT `purchase_order_item_ibfk_1` FOREIGN KEY (`po_id`) REFERENCES `purchase_order` (`po_id`) ON DELETE CASCADE,
  CONSTRAINT `purchase_order_item_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `product_catalogue` (`product_id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `purchase_order_item`
--

LOCK TABLES `purchase_order_item` WRITE;
/*!40000 ALTER TABLE `purchase_order_item` DISABLE KEYS */;
/*!40000 ALTER TABLE `purchase_order_item` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `quotation`
--

DROP TABLE IF EXISTS `quotation`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `quotation` (
  `quotation_id` int NOT NULL AUTO_INCREMENT,
  `customer_id` int NOT NULL,
  `property_id` int DEFAULT NULL,
  `quotation_number` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'e.g., QT-2025-001',
  `system_size_kw` decimal(8,2) NOT NULL COMMENT 'Recommended system capacity in kW',
  `total_cost` decimal(12,2) NOT NULL,
  `itemized_breakdown` text COLLATE utf8mb4_unicode_ci COMMENT 'JSON structure of components and costs',
  `discount_percent` decimal(5,2) DEFAULT '0.00',
  `tax_percent` decimal(5,2) DEFAULT '0.00',
  `final_amount` decimal(12,2) NOT NULL,
  `status` enum('Draft','Pending Approval','Approved','Rejected','Sent to Customer','Converted') COLLATE utf8mb4_unicode_ci DEFAULT 'Draft',
  `approved_by` int DEFAULT NULL,
  `approved_date` datetime DEFAULT NULL,
  `rejection_reason` text COLLATE utf8mb4_unicode_ci,
  `sent_to_customer_date` datetime DEFAULT NULL,
  `valid_until` date DEFAULT NULL,
  `created_by` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`quotation_id`),
  UNIQUE KEY `quotation_number` (`quotation_number`),
  KEY `property_id` (`property_id`),
  KEY `created_by` (`created_by`),
  KEY `approved_by` (`approved_by`),
  KEY `idx_quotation_customer` (`customer_id`),
  KEY `idx_quotation_status` (`status`),
  KEY `idx_quotation_number` (`quotation_number`),
  KEY `idx_quotation_customer_status` (`customer_id`,`status`),
  CONSTRAINT `quotation_ibfk_1` FOREIGN KEY (`customer_id`) REFERENCES `customer` (`customer_id`) ON DELETE RESTRICT,
  CONSTRAINT `quotation_ibfk_2` FOREIGN KEY (`property_id`) REFERENCES `property` (`property_id`) ON DELETE SET NULL,
  CONSTRAINT `quotation_ibfk_3` FOREIGN KEY (`created_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL,
  CONSTRAINT `quotation_ibfk_4` FOREIGN KEY (`approved_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `quotation`
--

LOCK TABLES `quotation` WRITE;
/*!40000 ALTER TABLE `quotation` DISABLE KEYS */;
/*!40000 ALTER TABLE `quotation` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `supplier`
--

DROP TABLE IF EXISTS `supplier`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `supplier` (
  `supplier_id` int NOT NULL AUTO_INCREMENT,
  `supplier_name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `contact_person` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `phone` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `city` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `address` text COLLATE utf8mb4_unicode_ci,
  `product_categories` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Comma-separated: Panels, Inverters, Batteries',
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`supplier_id`),
  KEY `idx_supplier_name` (`supplier_name`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `supplier`
--

LOCK TABLES `supplier` WRITE;
/*!40000 ALTER TABLE `supplier` DISABLE KEYS */;
INSERT INTO `supplier` VALUES (1,'JA Solar Pakistan','Ahmed Khan','+92-300-1111111','info@jasolar.pk','Lahore',NULL,'Solar Panel',1,'2026-06-04 22:13:37','2026-06-04 22:13:37'),(2,'Huawei Technologies','Sarah Ali','+92-321-2222222','sales@huawei.pk','Karachi',NULL,'Inverter,Battery',1,'2026-06-04 22:13:37','2026-06-04 22:13:37'),(3,'Canadian Solar Pakistan','Bilal Ahmed','+92-300-3333333','contact@canadiansolar.pk','Islamabad',NULL,'Solar Panel',1,'2026-06-04 22:13:37','2026-06-04 22:13:37');
/*!40000 ALTER TABLE `supplier` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `technician`
--

DROP TABLE IF EXISTS `technician`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `technician` (
  `technician_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int DEFAULT NULL COMMENT 'Link to user table if technician has system access',
  `full_name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `phone` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `cnic` varchar(15) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `specialization` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'e.g., Panel Installation, Electrical Wiring',
  `certification_level` enum('Junior','Senior','Lead','Expert') COLLATE utf8mb4_unicode_ci DEFAULT 'Junior',
  `certifications` text COLLATE utf8mb4_unicode_ci COMMENT 'Comma-separated list of certifications',
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`technician_id`),
  UNIQUE KEY `user_id` (`user_id`),
  KEY `idx_technician_specialization` (`specialization`),
  KEY `idx_technician_active` (`is_active`),
  CONSTRAINT `technician_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `technician`
--

LOCK TABLES `technician` WRITE;
/*!40000 ALTER TABLE `technician` DISABLE KEYS */;
/*!40000 ALTER TABLE `technician` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `user`
--

DROP TABLE IF EXISTS `user`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `user` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `email` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `phone` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `password_hash` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Hashed password using bcrypt/SHA256',
  `role` enum('Admin','Sales Executive','Technician','Accountant','Manager') COLLATE utf8mb4_unicode_ci NOT NULL,
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `last_login` datetime DEFAULT NULL,
  `failed_login_attempts` int DEFAULT '0',
  `account_locked_until` datetime DEFAULT NULL,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `email` (`email`),
  KEY `idx_user_email` (`email`),
  KEY `idx_user_role` (`role`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `user`
--

LOCK TABLES `user` WRITE;
/*!40000 ALTER TABLE `user` DISABLE KEYS */;
INSERT INTO `user` VALUES (1,'System Administrator','admin@solarenergy.pk','+92-300-1234567','$2y$10$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi','Admin',1,'2026-06-04 22:13:37','2026-06-04 22:13:37',NULL,0,NULL);
/*!40000 ALTER TABLE `user` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary view structure for view `vw_active_projects`
--

DROP TABLE IF EXISTS `vw_active_projects`;
/*!50001 DROP VIEW IF EXISTS `vw_active_projects`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_active_projects` AS SELECT 
 1 AS `installation_id`,
 1 AS `project_number`,
 1 AS `customer_name`,
 1 AS `property_address`,
 1 AS `system_capacity_kw`,
 1 AS `total_cost`,
 1 AS `status`,
 1 AS `start_date`,
 1 AS `estimated_completion_date`,
 1 AS `total_work_orders`,
 1 AS `total_items`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_customer_lifetime_value`
--

DROP TABLE IF EXISTS `vw_customer_lifetime_value`;
/*!50001 DROP VIEW IF EXISTS `vw_customer_lifetime_value`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_customer_lifetime_value` AS SELECT 
 1 AS `customer_id`,
 1 AS `full_name`,
 1 AS `email`,
 1 AS `phone`,
 1 AS `city`,
 1 AS `status`,
 1 AS `customer_since`,
 1 AS `customer_age_days`,
 1 AS `total_installations`,
 1 AS `total_quotations`,
 1 AS `total_project_value`,
 1 AS `total_revenue_received`,
 1 AS `outstanding_balance`,
 1 AS `total_maintenance_requests`,
 1 AS `annual_revenue`,
 1 AS `customer_tier`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_energy_production_summary`
--

DROP TABLE IF EXISTS `vw_energy_production_summary`;
/*!50001 DROP VIEW IF EXISTS `vw_energy_production_summary`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_energy_production_summary` AS SELECT 
 1 AS `installation_id`,
 1 AS `project_number`,
 1 AS `customer_name`,
 1 AS `system_capacity_kw`,
 1 AS `total_readings`,
 1 AS `total_kwh_generated`,
 1 AS `total_kwh_consumed`,
 1 AS `total_kwh_exported`,
 1 AS `total_kwh_imported`,
 1 AS `total_kwh_per_kw_installed`,
 1 AS `avg_daily_generation`,
 1 AS `self_consumption_percent`,
 1 AS `first_reading_date`,
 1 AS `last_reading_date`,
 1 AS `monitoring_duration_days`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_installation_pipeline`
--

DROP TABLE IF EXISTS `vw_installation_pipeline`;
/*!50001 DROP VIEW IF EXISTS `vw_installation_pipeline`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_installation_pipeline` AS SELECT 
 1 AS `installation_id`,
 1 AS `project_number`,
 1 AS `customer_name`,
 1 AS `customer_phone`,
 1 AS `customer_email`,
 1 AS `city`,
 1 AS `system_capacity_kw`,
 1 AS `project_value`,
 1 AS `project_status`,
 1 AS `start_date`,
 1 AS `estimated_completion_date`,
 1 AS `actual_completion_date`,
 1 AS `project_duration_days`,
 1 AS `total_work_orders`,
 1 AS `completed_work_orders`,
 1 AS `total_inspections`,
 1 AS `total_invoiced`,
 1 AS `total_payments_received`,
 1 AS `outstanding_balance`,
 1 AS `payment_completion_percent`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_inventory_turnover`
--

DROP TABLE IF EXISTS `vw_inventory_turnover`;
/*!50001 DROP VIEW IF EXISTS `vw_inventory_turnover`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_inventory_turnover` AS SELECT 
 1 AS `product_id`,
 1 AS `product_name`,
 1 AS `category`,
 1 AS `supplier_name`,
 1 AS `current_stock`,
 1 AS `minimum_stock_level`,
 1 AS `unit_price`,
 1 AS `inventory_value`,
 1 AS `times_used_in_installations`,
 1 AS `total_quantity_allocated`,
 1 AS `stock_status`,
 1 AS `last_used_date`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_low_stock_products`
--

DROP TABLE IF EXISTS `vw_low_stock_products`;
/*!50001 DROP VIEW IF EXISTS `vw_low_stock_products`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_low_stock_products` AS SELECT 
 1 AS `product_id`,
 1 AS `product_name`,
 1 AS `category`,
 1 AS `supplier_name`,
 1 AS `stock_quantity`,
 1 AS `minimum_stock_level`,
 1 AS `shortage_quantity`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_overdue_invoices`
--

DROP TABLE IF EXISTS `vw_overdue_invoices`;
/*!50001 DROP VIEW IF EXISTS `vw_overdue_invoices`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_overdue_invoices` AS SELECT 
 1 AS `invoice_id`,
 1 AS `invoice_number`,
 1 AS `customer_name`,
 1 AS `email`,
 1 AS `phone`,
 1 AS `invoice_date`,
 1 AS `due_date`,
 1 AS `total_amount`,
 1 AS `amount_paid`,
 1 AS `balance_due`,
 1 AS `days_overdue`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_revenue_analysis`
--

DROP TABLE IF EXISTS `vw_revenue_analysis`;
/*!50001 DROP VIEW IF EXISTS `vw_revenue_analysis`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_revenue_analysis` AS SELECT 
 1 AS `invoice_month`,
 1 AS `total_invoices`,
 1 AS `total_invoiced`,
 1 AS `total_received`,
 1 AS `total_outstanding`,
 1 AS `fully_paid_revenue`,
 1 AS `overdue_amount`,
 1 AS `collection_rate_percent`,
 1 AS `unique_customers`,
 1 AS `fully_paid_customers`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_sales_funnel`
--

DROP TABLE IF EXISTS `vw_sales_funnel`;
/*!50001 DROP VIEW IF EXISTS `vw_sales_funnel`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_sales_funnel` AS SELECT 
 1 AS `month`,
 1 AS `total_leads`,
 1 AS `qualified_leads`,
 1 AS `quotations_generated`,
 1 AS `quotations_approved`,
 1 AS `projects_started`,
 1 AS `projects_completed`,
 1 AS `total_project_value`,
 1 AS `lead_to_customer_conversion_rate`,
 1 AS `quotation_to_project_conversion_rate`,
 1 AS `project_completion_rate`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_technician_performance`
--

DROP TABLE IF EXISTS `vw_technician_performance`;
/*!50001 DROP VIEW IF EXISTS `vw_technician_performance`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_technician_performance` AS SELECT 
 1 AS `technician_id`,
 1 AS `full_name`,
 1 AS `specialization`,
 1 AS `certification_level`,
 1 AS `total_work_orders`,
 1 AS `completed_work_orders`,
 1 AS `active_work_orders`,
 1 AS `total_inspections`,
 1 AS `passed_inspections`,
 1 AS `total_maintenance_requests`,
 1 AS `resolved_maintenance`,
 1 AS `inspection_pass_rate`*/;
SET character_set_client = @saved_cs_client;

--
-- Table structure for table `work_order`
--

DROP TABLE IF EXISTS `work_order`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `work_order` (
  `work_order_id` int NOT NULL AUTO_INCREMENT,
  `work_order_number` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'e.g., WO-2025-001',
  `installation_id` int NOT NULL,
  `technician_id` int DEFAULT NULL,
  `work_type` enum('Installation','Repair','Maintenance','Inspection','Upgrade') COLLATE utf8mb4_unicode_ci NOT NULL,
  `scheduled_date` date DEFAULT NULL,
  `scheduled_time` time DEFAULT NULL,
  `status` enum('Pending','Scheduled','In Progress','Completed','Cancelled') COLLATE utf8mb4_unicode_ci DEFAULT 'Pending',
  `completed_date` datetime DEFAULT NULL,
  `priority` enum('Low','Medium','High','Urgent') COLLATE utf8mb4_unicode_ci DEFAULT 'Medium',
  `notes` text COLLATE utf8mb4_unicode_ci,
  `completion_notes` text COLLATE utf8mb4_unicode_ci,
  `created_by` int DEFAULT NULL,
  `created_at` datetime DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`work_order_id`),
  UNIQUE KEY `work_order_number` (`work_order_number`),
  KEY `created_by` (`created_by`),
  KEY `idx_work_order_installation` (`installation_id`),
  KEY `idx_work_order_technician` (`technician_id`),
  KEY `idx_work_order_status` (`status`),
  KEY `idx_work_order_scheduled_date` (`scheduled_date`),
  KEY `idx_work_order_technician_status` (`technician_id`,`status`),
  CONSTRAINT `work_order_ibfk_1` FOREIGN KEY (`installation_id`) REFERENCES `installation` (`installation_id`) ON DELETE RESTRICT,
  CONSTRAINT `work_order_ibfk_2` FOREIGN KEY (`technician_id`) REFERENCES `technician` (`technician_id`) ON DELETE SET NULL,
  CONSTRAINT `work_order_ibfk_3` FOREIGN KEY (`created_by`) REFERENCES `user` (`user_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `work_order`
--

LOCK TABLES `work_order` WRITE;
/*!40000 ALTER TABLE `work_order` DISABLE KEYS */;
/*!40000 ALTER TABLE `work_order` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Final view structure for view `vw_active_projects`
--

/*!50001 DROP VIEW IF EXISTS `vw_active_projects`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_active_projects` AS select `i`.`installation_id` AS `installation_id`,`i`.`project_number` AS `project_number`,`c`.`full_name` AS `customer_name`,`p`.`address` AS `property_address`,`i`.`system_capacity_kw` AS `system_capacity_kw`,`i`.`total_cost` AS `total_cost`,`i`.`status` AS `status`,`i`.`start_date` AS `start_date`,`i`.`estimated_completion_date` AS `estimated_completion_date`,count(distinct `wo`.`work_order_id`) AS `total_work_orders`,count(distinct `ii`.`item_id`) AS `total_items` from ((((`installation` `i` join `customer` `c` on((`i`.`customer_id` = `c`.`customer_id`))) join `property` `p` on((`i`.`property_id` = `p`.`property_id`))) left join `work_order` `wo` on((`i`.`installation_id` = `wo`.`installation_id`))) left join `installation_item` `ii` on((`i`.`installation_id` = `ii`.`installation_id`))) where (`i`.`status` not in ('Completed','Cancelled')) group by `i`.`installation_id` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_customer_lifetime_value`
--

/*!50001 DROP VIEW IF EXISTS `vw_customer_lifetime_value`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_customer_lifetime_value` AS select `c`.`customer_id` AS `customer_id`,`c`.`full_name` AS `full_name`,`c`.`email` AS `email`,`c`.`phone` AS `phone`,`c`.`city` AS `city`,`c`.`status` AS `status`,`c`.`created_at` AS `customer_since`,(to_days(curdate()) - to_days(`c`.`created_at`)) AS `customer_age_days`,count(distinct `i`.`installation_id`) AS `total_installations`,count(distinct `q`.`quotation_id`) AS `total_quotations`,coalesce(sum(`i`.`total_cost`),0) AS `total_project_value`,coalesce(sum(`inv`.`amount_paid`),0) AS `total_revenue_received`,coalesce(sum(`inv`.`balance_due`),0) AS `outstanding_balance`,count(distinct `mr`.`request_id`) AS `total_maintenance_requests`,round((coalesce(sum(`inv`.`amount_paid`),0) / nullif(((to_days(curdate()) - to_days(`c`.`created_at`)) / 365),0)),2) AS `annual_revenue`,(case when (count(distinct `i`.`installation_id`) = 0) then 'Lead Only' when (count(distinct `i`.`installation_id`) = 1) then 'Single Project' when (count(distinct `i`.`installation_id`) > 1) then 'Repeat Customer' end) AS `customer_tier` from ((((`customer` `c` left join `installation` `i` on((`c`.`customer_id` = `i`.`customer_id`))) left join `quotation` `q` on((`c`.`customer_id` = `q`.`customer_id`))) left join `invoice` `inv` on((`c`.`customer_id` = `inv`.`customer_id`))) left join `maintenance_request` `mr` on((`c`.`customer_id` = `mr`.`customer_id`))) group by `c`.`customer_id` order by `total_revenue_received` desc */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_energy_production_summary`
--

/*!50001 DROP VIEW IF EXISTS `vw_energy_production_summary`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_energy_production_summary` AS select `i`.`installation_id` AS `installation_id`,`i`.`project_number` AS `project_number`,`c`.`full_name` AS `customer_name`,`i`.`system_capacity_kw` AS `system_capacity_kw`,count(distinct `er`.`reading_id`) AS `total_readings`,coalesce(sum(`er`.`kwh_generated`),0) AS `total_kwh_generated`,coalesce(sum(`er`.`kwh_consumed`),0) AS `total_kwh_consumed`,coalesce(sum(`er`.`kwh_exported`),0) AS `total_kwh_exported`,coalesce(sum(`er`.`kwh_imported`),0) AS `total_kwh_imported`,round((coalesce(sum(`er`.`kwh_generated`),0) / nullif(`i`.`system_capacity_kw`,0)),2) AS `total_kwh_per_kw_installed`,round(coalesce(avg(`er`.`kwh_generated`),0),2) AS `avg_daily_generation`,round(((coalesce(sum((`er`.`kwh_consumed` - coalesce(`er`.`kwh_imported`,0))),0) * 100.0) / nullif(sum(`er`.`kwh_consumed`),0)),2) AS `self_consumption_percent`,min(`er`.`reading_date`) AS `first_reading_date`,max(`er`.`reading_date`) AS `last_reading_date`,(to_days(max(`er`.`reading_date`)) - to_days(min(`er`.`reading_date`))) AS `monitoring_duration_days` from ((`installation` `i` join `customer` `c` on((`i`.`customer_id` = `c`.`customer_id`))) left join `energy_reading` `er` on((`i`.`installation_id` = `er`.`installation_id`))) where (`i`.`status` = 'Completed') group by `i`.`installation_id` having (`total_readings` > 0) order by `total_kwh_generated` desc */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_installation_pipeline`
--

/*!50001 DROP VIEW IF EXISTS `vw_installation_pipeline`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_installation_pipeline` AS select `i`.`installation_id` AS `installation_id`,`i`.`project_number` AS `project_number`,`c`.`full_name` AS `customer_name`,`c`.`phone` AS `customer_phone`,`c`.`email` AS `customer_email`,`p`.`city` AS `city`,`i`.`system_capacity_kw` AS `system_capacity_kw`,`i`.`total_cost` AS `project_value`,`i`.`status` AS `project_status`,`i`.`start_date` AS `start_date`,`i`.`estimated_completion_date` AS `estimated_completion_date`,`i`.`actual_completion_date` AS `actual_completion_date`,(to_days(coalesce(`i`.`actual_completion_date`,curdate())) - to_days(`i`.`start_date`)) AS `project_duration_days`,count(distinct `wo`.`work_order_id`) AS `total_work_orders`,count(distinct (case when (`wo`.`status` = 'Completed') then `wo`.`work_order_id` end)) AS `completed_work_orders`,count(distinct `insp`.`inspection_id`) AS `total_inspections`,coalesce(sum(`inv`.`total_amount`),0) AS `total_invoiced`,coalesce(sum(`inv`.`amount_paid`),0) AS `total_payments_received`,coalesce(sum(`inv`.`balance_due`),0) AS `outstanding_balance`,round(((coalesce(sum(`inv`.`amount_paid`),0) * 100.0) / nullif(`i`.`total_cost`,0)),2) AS `payment_completion_percent` from (((((`installation` `i` join `customer` `c` on((`i`.`customer_id` = `c`.`customer_id`))) join `property` `p` on((`i`.`property_id` = `p`.`property_id`))) left join `work_order` `wo` on((`i`.`installation_id` = `wo`.`installation_id`))) left join `inspection` `insp` on((`i`.`installation_id` = `insp`.`installation_id`))) left join `invoice` `inv` on((`i`.`installation_id` = `inv`.`installation_id`))) group by `i`.`installation_id` order by `i`.`created_at` desc */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_inventory_turnover`
--

/*!50001 DROP VIEW IF EXISTS `vw_inventory_turnover`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_inventory_turnover` AS select `pc`.`product_id` AS `product_id`,`pc`.`product_name` AS `product_name`,`pc`.`category` AS `category`,`s`.`supplier_name` AS `supplier_name`,`pc`.`stock_quantity` AS `current_stock`,`pc`.`minimum_stock_level` AS `minimum_stock_level`,`pc`.`unit_price` AS `unit_price`,(`pc`.`stock_quantity` * `pc`.`unit_price`) AS `inventory_value`,count(distinct `ii`.`installation_id`) AS `times_used_in_installations`,coalesce(sum(`ii`.`quantity`),0) AS `total_quantity_allocated`,(case when (`pc`.`stock_quantity` < `pc`.`minimum_stock_level`) then 'Critical' when (`pc`.`stock_quantity` < (`pc`.`minimum_stock_level` * 1.5)) then 'Low' when (`pc`.`stock_quantity` > (`pc`.`minimum_stock_level` * 3)) then 'Overstocked' else 'Normal' end) AS `stock_status`,max(`ii`.`allocated_date`) AS `last_used_date` from ((`product_catalogue` `pc` left join `supplier` `s` on((`pc`.`supplier_id` = `s`.`supplier_id`))) left join `installation_item` `ii` on((`pc`.`product_id` = `ii`.`product_id`))) where (`pc`.`is_active` = true) group by `pc`.`product_id` order by `times_used_in_installations` desc */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_low_stock_products`
--

/*!50001 DROP VIEW IF EXISTS `vw_low_stock_products`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_low_stock_products` AS select `pc`.`product_id` AS `product_id`,`pc`.`product_name` AS `product_name`,`pc`.`category` AS `category`,`s`.`supplier_name` AS `supplier_name`,`pc`.`stock_quantity` AS `stock_quantity`,`pc`.`minimum_stock_level` AS `minimum_stock_level`,(`pc`.`minimum_stock_level` - `pc`.`stock_quantity`) AS `shortage_quantity` from (`product_catalogue` `pc` left join `supplier` `s` on((`pc`.`supplier_id` = `s`.`supplier_id`))) where ((`pc`.`stock_quantity` < `pc`.`minimum_stock_level`) and (`pc`.`is_active` = true)) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_overdue_invoices`
--

/*!50001 DROP VIEW IF EXISTS `vw_overdue_invoices`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_overdue_invoices` AS select `inv`.`invoice_id` AS `invoice_id`,`inv`.`invoice_number` AS `invoice_number`,`c`.`full_name` AS `customer_name`,`c`.`email` AS `email`,`c`.`phone` AS `phone`,`inv`.`invoice_date` AS `invoice_date`,`inv`.`due_date` AS `due_date`,`inv`.`total_amount` AS `total_amount`,`inv`.`amount_paid` AS `amount_paid`,`inv`.`balance_due` AS `balance_due`,(to_days(curdate()) - to_days(`inv`.`due_date`)) AS `days_overdue` from (`invoice` `inv` join `customer` `c` on((`inv`.`customer_id` = `c`.`customer_id`))) where (`inv`.`status` = 'Overdue') order by (to_days(curdate()) - to_days(`inv`.`due_date`)) desc */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_revenue_analysis`
--

/*!50001 DROP VIEW IF EXISTS `vw_revenue_analysis`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_revenue_analysis` AS select date_format(`inv`.`invoice_date`,'%Y-%m') AS `invoice_month`,count(distinct `inv`.`invoice_id`) AS `total_invoices`,sum(`inv`.`total_amount`) AS `total_invoiced`,sum(`inv`.`amount_paid`) AS `total_received`,sum(`inv`.`balance_due`) AS `total_outstanding`,sum((case when (`inv`.`status` = 'Paid') then `inv`.`total_amount` else 0 end)) AS `fully_paid_revenue`,sum((case when (`inv`.`status` = 'Overdue') then `inv`.`balance_due` else 0 end)) AS `overdue_amount`,round(((sum(`inv`.`amount_paid`) * 100.0) / nullif(sum(`inv`.`total_amount`),0)),2) AS `collection_rate_percent`,count(distinct `inv`.`customer_id`) AS `unique_customers`,count(distinct (case when (`inv`.`status` = 'Paid') then `inv`.`customer_id` end)) AS `fully_paid_customers` from `invoice` `inv` group by date_format(`inv`.`invoice_date`,'%Y-%m') order by `invoice_month` desc */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_sales_funnel`
--

/*!50001 DROP VIEW IF EXISTS `vw_sales_funnel`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_sales_funnel` AS select date_format(`c`.`created_at`,'%Y-%m') AS `month`,count(distinct `c`.`customer_id`) AS `total_leads`,count(distinct (case when (`c`.`status` in ('Prospect','Customer')) then `c`.`customer_id` end)) AS `qualified_leads`,count(distinct `q`.`quotation_id`) AS `quotations_generated`,count(distinct (case when (`q`.`status` = 'Approved') then `q`.`quotation_id` end)) AS `quotations_approved`,count(distinct `i`.`installation_id`) AS `projects_started`,count(distinct (case when (`i`.`status` = 'Completed') then `i`.`installation_id` end)) AS `projects_completed`,coalesce(sum((case when (`i`.`installation_id` is not null) then `i`.`total_cost` end)),0) AS `total_project_value`,round(((count(distinct (case when (`c`.`status` = 'Customer') then `c`.`customer_id` end)) * 100.0) / nullif(count(distinct `c`.`customer_id`),0)),2) AS `lead_to_customer_conversion_rate`,round(((count(distinct `i`.`installation_id`) * 100.0) / nullif(count(distinct `q`.`quotation_id`),0)),2) AS `quotation_to_project_conversion_rate`,round(((count(distinct (case when (`i`.`status` = 'Completed') then `i`.`installation_id` end)) * 100.0) / nullif(count(distinct `i`.`installation_id`),0)),2) AS `project_completion_rate` from ((`customer` `c` left join `quotation` `q` on((`c`.`customer_id` = `q`.`customer_id`))) left join `installation` `i` on((`c`.`customer_id` = `i`.`customer_id`))) group by date_format(`c`.`created_at`,'%Y-%m') order by `month` desc */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_technician_performance`
--

/*!50001 DROP VIEW IF EXISTS `vw_technician_performance`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_technician_performance` AS select `t`.`technician_id` AS `technician_id`,`t`.`full_name` AS `full_name`,`t`.`specialization` AS `specialization`,`t`.`certification_level` AS `certification_level`,count(distinct `wo`.`work_order_id`) AS `total_work_orders`,sum((case when (`wo`.`status` = 'Completed') then 1 else 0 end)) AS `completed_work_orders`,sum((case when (`wo`.`status` = 'In Progress') then 1 else 0 end)) AS `active_work_orders`,count(distinct `insp`.`inspection_id`) AS `total_inspections`,sum((case when (`insp`.`result` = 'Pass') then 1 else 0 end)) AS `passed_inspections`,count(distinct `mr`.`request_id`) AS `total_maintenance_requests`,sum((case when (`mr`.`status` = 'Resolved') then 1 else 0 end)) AS `resolved_maintenance`,round(((sum((case when (`insp`.`result` = 'Pass') then 1 else 0 end)) * 100.0) / nullif(count(distinct `insp`.`inspection_id`),0)),2) AS `inspection_pass_rate` from (((`technician` `t` left join `work_order` `wo` on((`t`.`technician_id` = `wo`.`technician_id`))) left join `inspection` `insp` on((`t`.`technician_id` = `insp`.`technician_id`))) left join `maintenance_request` `mr` on((`t`.`technician_id` = `mr`.`technician_id`))) where (`t`.`is_active` = true) group by `t`.`technician_id` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-06-04 22:15:53
