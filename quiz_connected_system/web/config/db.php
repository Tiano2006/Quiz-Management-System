<?php
$host = 'localhost';
$dbname = 'quiz_connected_db';
$username = 'root';
$password = '';
try {
    $pdo = new PDO("mysql:host=$host;dbname=$dbname;charset=utf8mb4", $username, $password);
    $pdo->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
} catch (PDOException $e) {
    die('Database connection failed: ' . $e->getMessage());
}
session_start();
function require_login() { if (!isset($_SESSION['user'])) { header('Location: /login.php'); exit; } }
function require_admin() { require_login(); if ($_SESSION['user']['role'] !== 'admin') { header('Location: /student/dashboard.php'); exit; } }
function require_student() { require_login(); if ($_SESSION['user']['role'] !== 'student') { header('Location: /admin/dashboard.php'); exit; } }
?>
