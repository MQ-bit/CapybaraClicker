using System;
using NUnit.Framework;

// PlayerPrefsAttendanceRepository가 이메일 없이 만들어지지 않는지 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
    [Test]
    public void 이메일이_null이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 이메일 null로 만들면 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(null));
    }

    [Test]
    public void 이메일이_빈_문자열이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 빈 이메일로 만들면 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(string.Empty));
    }
}
