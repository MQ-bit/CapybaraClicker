using System;
using System.Collections;

// 출석 보상 표를 불러오는 저장소의 약속.
public interface IAttendanceRewardTableRepository
{
    // 코루틴으로 돌린다. 받은 표는 onLoaded로, 받지 못했거나 규칙에 맞지 않은 이유는 onFailed로 넘긴다.
    IEnumerator Load(Action<AttendanceRewardTable> onLoaded, Action<string> onFailed);
}
