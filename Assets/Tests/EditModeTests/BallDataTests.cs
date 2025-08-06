using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BallDataTests
{
    // A Test behaves as an ordinary method
    [Test]
    public void BallDataTestsSimplePasses()
    {
        // Use the Assert class to test conditions
    }

    [Test]
    public void DefaultBallDataHasSmoothness1()
    {
        var ballData = ScriptableObject.CreateInstance<BallData>();
        Assert.AreEqual(1, ballData.smoothness);
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest]
    public IEnumerator BallDataTestsWithEnumeratorPasses()
    {
        // Use the Assert class to test conditions.
        // Use yield to skip a frame.
        yield return null;
    }
}
