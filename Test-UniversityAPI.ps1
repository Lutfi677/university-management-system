# PowerShell API Testing Script
# Test-UniversityAPI.ps1

# Configuration
$baseUrl = "http://localhost:5267"
$adminEmail = "admin@university.com"
$adminPassword = "Admin123456"

# Function to get admin token
function Get-AdminToken {
    $loginBody = @{
        email = $adminEmail
        password = $adminPassword
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "$baseUrl/api/Auth/login" -Method POST -Body $loginBody -ContentType "application/json"
    return $response.accessToken
}

# Function to test endpoint
function Test-Endpoint {
    param($Method, $Endpoint, $Body = $null, $Token = $null, $Description)
    
    Write-Host "`n=== Testing: $Description ===" -ForegroundColor Yellow
    
    try {
        $headers = @{"Content-Type" = "application/json"}
        if ($Token) {
            $headers["Authorization"] = "Bearer $Token"
        }
        
        $params = @{
            Uri = "$baseUrl$Endpoint"
            Method = $Method
            Headers = $headers
        }
        
        if ($Body) {
            $params["Body"] = $Body
        }
        
        $response = Invoke-RestMethod @params
        Write-Host " SUCCESS: $Description" -ForegroundColor Green
        Write-Host "Response: $($response | ConvertTo-Json -Depth 3)" -ForegroundColor Cyan
        return $response
    }
    catch {
        Write-Host " FAILED: $Description" -ForegroundColor Red
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# Main Test Suite
Write-Host "🚀 Starting University API Test Suite" -ForegroundColor Blue

# Test 1: Login
$token = Get-AdminToken
if (-not $token) {
    Write-Host " Cannot proceed without admin token" -ForegroundColor Red
    exit 1
}
Write-Host " Admin token obtained" -ForegroundColor Green

# Test 2: Verify Token
Test-Endpoint -Method POST -Endpoint "/api/Auth/verify" -Body "`"$token`"" -Description "Token Verification"

# Test 3: Get User ID
Test-Endpoint -Method GET -Endpoint "/api/Auth/userid" -Token $token -Description "Get User ID"

# Test 4: Get All Courses (Admin Only)
$courses = Test-Endpoint -Method GET -Endpoint "/api/courses" -Token $token -Description "Get All Courses (Admin)"

# Test 5: Create Course
$newCourse = @{
    courseCode = "PS001"
    title = "PowerShell API Testing"
    description = "Learn API testing with PowerShell"
    credits = 3
    departmentId = 1
    instructorId = $null
} | ConvertTo-Json

$createdCourse = Test-Endpoint -Method POST -Endpoint "/api/courses" -Body $newCourse -Token $token -Description "Create Course"

# Test 6: Get Course by Code
if ($createdCourse) {
    Test-Endpoint -Method GET -Endpoint "/api/courses/by-code/PS001" -Token $token -Description "Get Course by Code"
}

# Test 7: Get Students (Admin/Instructor)
Test-Endpoint -Method GET -Endpoint "/api/students" -Token $token -Description "Get All Students"

# Test 8: Create Student
$newStudent = @{
    firstName = "PowerShell"
    lastName = "Tester"
    email = "ps.tester@university.com"
    studentNumber = "PST001"
    departmentId = 1
} | ConvertTo-Json

$createdStudent = Test-Endpoint -Method POST -Endpoint "/api/students" -Body $newStudent -Token $token -Description "Create Student"

# Test 9: Update Course (if created)
if ($createdCourse) {
    $updateCourse = @{
        title = "Updated PowerShell API Testing"
        description = "Updated description for API testing"
        credits = 4
        departmentId = 1
        instructorId = $null
    } | ConvertTo-Json
    
    Test-Endpoint -Method PUT -Endpoint "/api/courses/$($createdCourse.courseId)" -Body $updateCourse -Token $token -Description "Update Course"
}

# Test 10: Cleanup (Delete created resources)
if ($createdCourse) {
    Test-Endpoint -Method DELETE -Endpoint "/api/courses/$($createdCourse.courseId)" -Token $token -Description "Delete Course"
}

if ($createdStudent) {
    Test-Endpoint -Method DELETE -Endpoint "/api/students/$($createdStudent.studentId)" -Token $token -Description "Delete Student"
}

# Test 11: Test Authorization (try without token)
Test-Endpoint -Method GET -Endpoint "/api/courses" -Description "Get Courses (No Token - Should Fail)"

Write-Host "`n🎉 Test Suite Completed!" -ForegroundColor Blue
Write-Host "Run this script anytime to test your API: ./Test-UniversityAPI.ps1" -ForegroundColor Green

# Instructions for running:
Write-Host "`n📝 Usage Instructions:" -ForegroundColor Yellow
Write-Host "1. Save this as Test-UniversityAPI.ps1"
Write-Host "2. Make sure your API is running (dotnet run)"
Write-Host "3. Run: ./Test-UniversityAPI.ps1"
Write-Host "4. Review the test results above"