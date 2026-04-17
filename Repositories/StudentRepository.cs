using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repositories;

public class StudentRepository : IStudentRepository 
{
    private readonly AppDbContext _context;
    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<(IEnumerable<Student> Students, int TotalCount)> GetAllAsync(StudentQueryParameters query)
    {
        // 1. AsQueryable(): Kita bersiap menyusun query, BELUM ditarik dari database
        var queryable = _context.Students.AsQueryable();

        // 2. FILTERING (Jurusan)
        if (!string.IsNullOrWhiteSpace(query.FilterMajor))
        {
            queryable = queryable.Where(s => s.Major.ToLower() == query.FilterMajor.ToLower());
        }

        // 3. SEARCHING (Nama)
        if (!string.IsNullOrWhiteSpace(query.SearchName))
        {
            queryable = queryable.Where(s => s.Name.ToLower().Contains(query.SearchName.ToLower()));
        }

        // 4. Hitung total data SEBELUM dipotong (Wajib untuk perhitungan jumlah halaman)
        var totalCount = await queryable.CountAsync();

        // 5. PAGINATION (Skip & Take)
        // Rumus Skip: (Halaman_Sekarang - 1) * Jumlah_Per_Halaman
        var students = await queryable
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(); // Baris inilah yang benar-benar menembak ke database!

        return (students, totalCount);
    }
    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Students.FindAsync(id);
    }

    public async Task<Student?> GetStudentWithCoursesAsync(int id)
    {
        return await _context.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(Student student)
    {
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
    public async Task<string> EnrollToCourseAsync(int studentId, int courseId)
    {
        var student = await _context.Students.FindAsync(studentId);
        if (student == null) return "Mahasiswa tidak ditemukan.";

        // 2. Cek apakah mata kuliahnya ada
        var course = await _context.Courses.FindAsync(courseId);
        if (course == null) return "Mata Kuliah tidak ditemukan.";

        // 3. Cek apakah sudah pernah mendaftar mata kuliah ini sebelumnya
        var alreadyEnrolled = await _context.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
        
        if (alreadyEnrolled) return "Mahasiswa sudah terdaftar di mata kuliah ini.";

        // 4. Jika semua aman, buat data KRS baru
        var newEnrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            Grade = "Belum Ada Nilai" // Default value
        };

        await _context.Enrollments.AddAsync(newEnrollment);
        await _context.SaveChangesAsync();

        return "Sukses";
    }
    public async Task<string> UpdateGradeAsync(int studentId, int courseId, string grade)
    {
        // Cari data KRS yang cocok dengan Mahasiswa dan Mata Kuliahnya
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

        if (enrollment == null) return "Mahasiswa tidak terdaftar di mata kuliah ini.";

        // Update nilainya
        enrollment.Grade = grade;
        await _context.SaveChangesAsync();
        
        return "sukses";
    }

    public async Task<string> DropCourseAsync(int studentId, int courseId)
    {
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

        if (enrollment == null) return "Mahasiswa tidak terdaftar di mata kuliah ini.";

        // Hapus data KRS
        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();

        return "sukses";
    }
    public async Task<bool> IsNimExistsAsync(string nim, int? excludeStudentId = null)
    {
        // Jika ada ID yang dikecualikan (digunakan saat Update)
        if (excludeStudentId.HasValue)
        {
            return await _context.Students.AnyAsync(s => s.NIM == nim && s.Id != excludeStudentId.Value);
        }

        // Digunakan saat Create baru
        return await _context.Students.AnyAsync(s => s.NIM == nim);
    }
}