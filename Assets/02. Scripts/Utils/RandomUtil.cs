using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 중복 없는 랜덤랜덤 필요해서 만든 클래스
/// </summary>
public class RandomUtil
{
    ///// <summary>
    ///// minInclusive와 maxExclusive 사이의 값중에 중복 없이 Count개를 골라 리턴한다.
    ///// Sample(0, 9, 3) => 0에서부터 8까지 값 중에 중복 없이 3개의 값을 리턴한다 
    ///// </summary>
    ///// <param name="minInclusive"></param>
    ///// <param name="maxExclusive"></param>
    ///// <returns></returns>
    //public static List<int> Sample(int minInclusive, int maxExclusive, int count)
    //{
    //    Debug.Assert(minInclusive < maxExclusive, "범위 최솟값이 최댓값보다 큽니다");
    //    //Debug.Assert(maxExclusive - minInclusive + 1 > count, $"{minInclusive}~{maxExclusive} 에서 나올 수 있는 숫자의 수보다 count가 더 많아요");

    //    // count 수가 범위에서 나올 수 있는 총 숫자보다 더 많아서 생길 수 있는 무한루프 방지
    //    if(count > minInclusive + maxExclusive + 1)
    //    {
    //        count = minInclusive + maxExclusive + 1;
    //    }

    //    List<int> samples = new List<int>();

    //    while (samples.Count < count) 
    //    {
    //        int randomValue = UnityEngine.Random.Range(minInclusive, maxExclusive);

    //        while (samples.Contains(randomValue))
    //        {
    //            randomValue = UnityEngine.Random.Range(minInclusive, maxExclusive);
    //        }

    //        //Debug.Log(randomValue);
    //        samples.Add(randomValue);
    //    }

    //    return samples;
    //}

    /// <summary>
    /// start에서 count만큼의 수 중 중복 없이 랜덤 sampleCount개를 리턴한다.
    /// 
    /// </summary>
    /// <returns></returns>
    public static List<int> Sample(int start, int count, int sampleCount)
    {
        Debug.Assert(sampleCount < count, "범위 최솟값이 최댓값보다 큽니다");

        // 랜덤하게 섞고, 앞에서부터 sampleCount개 만큼 가져오기
        return Enumerable.Range(start, count).OrderBy(item => Guid.NewGuid()).ToList().GetRange(0, sampleCount);
    }
}

