// 출석 상태를 불러오고 저장하는 저장소의 약속.
public interface IAttendanceRepository
{
    // 저장된 출석 상태를 돌려준다. 값이 없으면 0칸, 날짜 없음이다.
    Attendance Load();

    // 받은 칸 수와 마지막 수령 날짜를 함께 저장한다.
    void Save(IReadOnlyAttendance attendance);
}
