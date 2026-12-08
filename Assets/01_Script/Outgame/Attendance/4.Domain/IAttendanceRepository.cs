// 출석 상태를 불러오는 저장소의 약속.
public interface IAttendanceRepository
{
    // 저장된 출석 상태를 돌려준다. 값이 없으면 0칸, 날짜 없음이다.
    Attendance Load();
}
