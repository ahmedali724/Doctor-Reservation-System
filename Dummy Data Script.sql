-- =============================================
-- Doctor Reservation System Dummy Data
-- =============================================

USE DoctorAppDb;
GO

-- =============================================
-- Cities
-- =============================================

INSERT INTO Cities (Name)
VALUES
('Cairo'),
('Giza'),
('Alexandria');

-- =============================================
-- Areas
-- =============================================

INSERT INTO Areas (Name, CityId)
VALUES
('Nasr City', 1),
('Maadi', 1),
('Dokki', 2),
('Mohandessin', 2),
('Smouha', 3);

-- =============================================
-- Specializations
-- =============================================

INSERT INTO Specializations (Name, Image)
VALUES
('Cardiology', 'cardiology.jpg'),
('Dentistry', 'dentistry.jpg'),
('Dermatology', 'dermatology.jpg'),
('Neurology', 'neurology.jpg'),
('Pediatrics', 'pediatrics.jpg');

-- =============================================
-- Clinics
-- =============================================

INSERT INTO Clinics
(
    Name,
    CityId,
    AreaId,
    Address,
    PhoneNumber,
    Latitude,
    Longitude
)
VALUES
(
    'Care Clinic',
    1,
    1,
    'Nasr City Street 10',
    '01011111111',
    30.065,
    31.346
),
(
    'Smile Center',
    1,
    2,
    'Maadi Street 20',
    '01022222222',
    30.012,
    31.210
),
(
    'Elite Medical',
    2,
    3,
    'Dokki Street 5',
    '01033333333',
    30.038,
    31.200
),
(
    'Health Point',
    2,
    4,
    'Mohandessin Street 8',
    '01044444444',
    30.056,
    31.212
),
(
    'Kids Care',
    3,
    5,
    'Smouha Street 12',
    '01055555555',
    31.215,
    29.955
);

-- =============================================
-- Doctors
-- Gender:
-- 0 = Male
-- 1 = Female
-- =============================================

INSERT INTO Doctors
(
    Name,
    Gender,
    Email,
    SpecializationId,
    ClinicId,
    ExperienceYears,
    Fees,
    About,
    Rating,
    LicenseFile,
    IsApproved,
    CreatedAt
)
VALUES
(
    'Ahmed Hassan',
    0,
    'ahmed@doctor.com',
    1,
    1,
    10,
    400,
    'Experienced cardiologist',
    4.8,
    'license1.pdf',
    1,
    GETDATE()
),
(
    'Sara Mohamed',
    1,
    'sara@doctor.com',
    2,
    2,
    7,
    250,
    'Professional dentist',
    4.5,
    'license2.pdf',
    1,
    GETDATE()
),
(
    'Ali Mahmoud',
    0,
    'ali@doctor.com',
    3,
    3,
    5,
    300,
    'Skin care specialist',
    4.2,
    'license3.pdf',
    1,
    GETDATE()
),
(
    'Mona Adel',
    1,
    'mona@doctor.com',
    4,
    4,
    12,
    500,
    'Neurology consultant',
    4.9,
    'license4.pdf',
    1,
    GETDATE()
),
(
    'Nour Tarek',
    1,
    'nour@doctor.com',
    5,
    5,
    6,
    200,
    'Pediatrics specialist',
    4.6,
    'license5.pdf',
    1,
    GETDATE()
);

-- =============================================
-- Patients
-- BloodType Enum:
-- 0 = A_Positive
-- 1 = A_Negative
-- 2 = B_Positive
-- 3 = B_Negative
-- 4 = AB_Positive
-- 5 = AB_Negative
-- 6 = O_Positive
-- 7 = O_Negative
--
-- Gender:
-- 0 = Male
-- 1 = Female
-- =============================================

INSERT INTO Patients
(
    Name,
    Gender,
    BloodType,
    Address,
    Email
)
VALUES
(
    'Mohamed Ali',
    0,
    0,
    'Nasr City',
    'mohamed@gmail.com'
),
(
    'Salma Ahmed',
    1,
    2,
    'Maadi',
    'salma@gmail.com'
),
(
    'Omar Tarek',
    0,
    6,
    'Dokki',
    'omar@gmail.com'
),
(
    'Mariam Adel',
    1,
    4,
    'Alexandria',
    'mariam@gmail.com'
);

-- =============================================
-- Doctor Schedules
-- DayOfWeek:
-- Sunday = 0
-- Monday = 1
-- Tuesday = 2
-- Wednesday = 3
-- Thursday = 4
-- Friday = 5
-- Saturday = 6
-- =============================================

INSERT INTO DoctorSchedules
(
    DoctorId,
    DayOfWeek,
    StartTime,
    EndTime,
    AppointmentDuration
)
VALUES
(1, 0, '17:00', '21:00', 30),
(1, 2, '17:00', '21:00', 30),

(2, 1, '14:00', '18:00', 20),
(2, 3, '14:00', '18:00', 20),

(3, 0, '12:00', '16:00', 30),

(4, 4, '18:00', '22:00', 40),

(5, 5, '10:00', '14:00', 25);

-- =============================================
-- Doctor Unavailable Dates
-- =============================================

INSERT INTO DoctorUnavailableDates
(
    DoctorId,
    Date,
    Reason
)
VALUES
(1, '2026-05-20', 'Vacation'),
(3, '2026-05-18', 'Conference');

-- =============================================
-- Appointments
-- AppointmentStatus:
-- Pending = 0
-- Confirmed = 1
-- Completed = 2
-- Cancelled = 3
-- Rejected = 4
-- =============================================

INSERT INTO Appointments
(
    DoctorId,
    PatientId,
    AppointmentDate,
    StartTime,
    EndTime,
    Status,
    Notes,
    CreatedAt
)
VALUES
(
    1,
    1,
    '2026-05-15',
    '17:00',
    '17:30',
    1,
    'Heart checkup',
    GETDATE()
),
(
    2,
    2,
    '2026-05-16',
    '14:00',
    '14:20',
    0,
    'Teeth cleaning',
    GETDATE()
),
(
    3,
    3,
    '2026-05-17',
    '12:00',
    '12:30',
    2,
    'Skin consultation',
    GETDATE()
),
(
    5,
    4,
    '2026-05-18',
    '10:00',
    '10:25',
    1,
    'Child fever',
    GETDATE()
);

-- =============================================
-- Reviews
-- =============================================

INSERT INTO Reviews
(
    DoctorId,
    PatientId,
    Rate,
    Comment,
    CreatedAt
)
VALUES
(
    1,
    1,
    5,
    'Excellent doctor',
    GETDATE()
),
(
    2,
    2,
    4,
    'Very professional',
    GETDATE()
),
(
    3,
    3,
    4,
    'Helpful and friendly',
    GETDATE()
);

-- =============================================
-- Favorites
-- =============================================

INSERT INTO Favorites
(
    PatientId,
    DoctorId
)
VALUES
(1, 1),
(1, 2),
(2, 4),
(3, 1);

-- =============================================
-- Contact Messages
-- =============================================

INSERT INTO ContactMessages
(
    Name,
    Email,
    Subject,
    Message,
    CreatedAt
)
VALUES
(
    'Ahmed Ali',
    'ahmed@gmail.com',
    'Complaint',
    'The booking page is slow',
    GETDATE()
),
(
    'Sara Mohamed',
    'sara@gmail.com',
    'Question',
    'How can I reschedule my appointment?',
    GETDATE()
);

-- =============================================
-- Payments
-- =============================================

INSERT INTO Payments
(
    AppointmentId,
    Amount,
    PaymentMethod,
    PaymentStatus,
    TransactionId,
    PaidAt
)
VALUES
(
    1,
    400,
    'Cash',
    'Paid',
    'TXN1001',
    GETDATE()
),
(
    3,
    300,
    'Visa',
    'Paid',
    'TXN1002',
    GETDATE()
);

-- =============================================
-- DONE
-- =============================================