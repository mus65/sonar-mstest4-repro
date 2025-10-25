namespace test;

using System.IO;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void TestMethod1()
    {
        string str = Path.GetTempFileName();
        Assert.IsNotNull(str);
    }
}
