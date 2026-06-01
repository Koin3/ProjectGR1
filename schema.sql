CREATE SCHEMA IF NOT EXISTS public;

DROP TABLE IF EXISTS public.prescriptions CASCADE;
DROP TABLE IF EXISTS public.medical_history CASCADE;
DROP TABLE IF EXISTS public.appointments CASCADE;
DROP TABLE IF EXISTS public.diagnoses CASCADE;
DROP TABLE IF EXISTS public.doctors CASCADE;
DROP TABLE IF EXISTS public.patients CASCADE;
DROP TABLE IF EXISTS public.users CASCADE;

CREATE TABLE public.users (
    user_id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_text VARCHAR(256) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'Врач' CHECK (role IN ('Администратор', 'Врач', 'Регистратор'))
);

CREATE TABLE public.patients (
    patient_id SERIAL PRIMARY KEY,
    last_name VARCHAR(100) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    birth_date DATE NOT NULL,
    gender VARCHAR(10),
    phone VARCHAR(20),
    address TEXT,
    diagnosis_category TEXT
);

CREATE TABLE public.doctors (
    doctor_id SERIAL PRIMARY KEY,
    last_name VARCHAR(100) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    specialization VARCHAR(200) NOT NULL,
    phone VARCHAR(20),
    email VARCHAR(100)
);

CREATE TABLE public.diagnoses (
    diagnosis_id SERIAL PRIMARY KEY,
    code VARCHAR(10) NOT NULL,
    name VARCHAR(500) NOT NULL
);

CREATE TABLE public.appointments (
    appointment_id SERIAL PRIMARY KEY,
    patient_id INT NOT NULL REFERENCES public.patients(patient_id) ON DELETE CASCADE,
    doctor_id INT NOT NULL REFERENCES public.doctors(doctor_id) ON DELETE CASCADE,
    appointment_date TIMESTAMP NOT NULL,
    complaints TEXT,
    status VARCHAR(20) DEFAULT 'Завершён' CHECK (status IN ('Запланирован', 'Завершён', 'Отменён'))
);

CREATE TABLE public.medical_history (
    history_id SERIAL PRIMARY KEY,
    appointment_id INT NOT NULL REFERENCES public.appointments(appointment_id) ON DELETE CASCADE,
    diagnosis_text TEXT,
    symptoms TEXT
);

CREATE TABLE public.prescriptions (
    prescription_id SERIAL PRIMARY KEY,
    appointment_id INT NOT NULL REFERENCES public.appointments(appointment_id) ON DELETE CASCADE,
    medication_name VARCHAR(300) NOT NULL,
    dosage VARCHAR(200),
    duration VARCHAR(200),
    notes TEXT
);

CREATE INDEX idx_appointments_patient ON public.appointments(patient_id);
CREATE INDEX idx_appointments_doctor ON public.appointments(doctor_id);
CREATE INDEX idx_appointments_date ON public.appointments(appointment_date);
CREATE INDEX idx_medical_history_appointment ON public.medical_history(appointment_id);
CREATE INDEX idx_prescriptions_appointment ON public.prescriptions(appointment_id);

INSERT INTO public.users (username, password_text, role) VALUES
('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Администратор');
