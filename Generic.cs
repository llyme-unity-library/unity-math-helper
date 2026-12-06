using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CollectionHelper;
using TextHelper;
using UnityEngine;

namespace MathHelper
{
    public static class Generic
    {
        public const float PI2 = Mathf.PI * 2f;

        public static readonly Regex NUMBERS = new(@"\d*\.?\d+");

        /// <summary>
        /// x = Min;
        /// y = Max;
        /// Inclusive
        /// </summary>
        public static float Random(this Vector2 vector) =>
            UnityEngine.Random.Range(vector.x, vector.y);

        public static Matrix4x4 AbsScaleWorldMatrix(this Transform transform) =>
            Matrix4x4.TRS(
                transform.position,
                transform.rotation,
                transform.lossyScale.Abs()
            );

        public static Vector3 Abs(this Vector3 vector) =>
            new(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));

        /// <summary>
        /// Transforms a 2D direction with the given matrix.
        /// <br/>
        /// The resulting direction will be stretched to fit the matrix
        /// in an elliptical shape,
        /// assuming the direction is a normalized vector.
        /// </summary>
        public static Vector2 TransformDirection(
            this Matrix4x4 matrix,
            Vector2 direction
        )
        {
            Vector3 scale = matrix.lossyScale;

            if (scale == Vector3.zero)
                return matrix.GetPosition();

            float radians =
                matrix.rotation.eulerAngles.z * Mathf.Deg2Rad
                - Mathf.Atan2(direction.y, direction.x);

            radians = Mathf.Atan2(
                -scale.x * Mathf.Sin(radians),
                scale.y * Mathf.Cos(radians)
            );

            Vector2 position =
                matrix
                * new Vector2(
                    Mathf.Cos(radians) * 0.5f,
                    Mathf.Sin(radians) * 0.5f
                );

            return position + (Vector2)matrix.GetPosition();
        }

        public static Quaternion Euler(this Vector2 vector) =>
            Quaternion.Euler(
                new(0f, 0f, Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg)
            );

        public static RectTransform MoveAndClampToCanvas(
            this RectTransform rectTransform,
            Canvas canvas,
            RectTransform canvasRectTransform,
            Vector2 position
        )
        {
            Vector2 ratio = CanvasToRectRatio(canvas, canvasRectTransform);

            rectTransform.anchoredPosition = position * ratio;

            return Clamp(rectTransform, Screen.safeArea.size * ratio);
        }

        /// <summary>
        /// Clamps to `Screen.safeArea.size`.
        /// </summary>
        public static RectTransform ClampToScreen(
            this RectTransform rectTransform
        ) => Clamp(rectTransform, Screen.safeArea.size);

        public static RectTransform ClampToCanvas(
            this RectTransform rectTransform,
            Canvas canvas,
            RectTransform canvasRectTransform
        ) =>
            Clamp(
                rectTransform,
                Screen.safeArea.size
                    * CanvasToRectRatio(canvas, canvasRectTransform)
            );

        public static Vector2 ToCanvasPosition(
            this Vector2 position,
            Canvas canvas,
            RectTransform canvasRectTransform
        ) => position * CanvasToRectRatio(canvas, canvasRectTransform);

        public static Vector2 CanvasToRectRatio(
            this Canvas canvas,
            RectTransform rectTransform
        ) => rectTransform.rect.size / canvas.pixelRect.size;

        /// <summary>
        /// Clamps the given RectTransform within the Vector2.
        /// </summary>
        public static RectTransform Clamp(
            this RectTransform rectTransform,
            Vector2 screenSize
        )
        {
            Vector2 size = rectTransform.sizeDelta;
            Vector2 pivot = rectTransform.pivot;

            rectTransform.anchoredPosition = new(
                Mathf.Clamp(
                    rectTransform.anchoredPosition.x,
                    pivot.x * size.x,
                    screenSize.x - (1f - pivot.x) * size.x
                ),
                Mathf.Clamp(
                    rectTransform.anchoredPosition.y,
                    pivot.y * size.y,
                    screenSize.y - (1f - pivot.y) * size.y
                )
            );

            return rectTransform;
        }

        /// <summary>
        /// Binary search but prefers inserting at the right-side
        /// if there are equal values.
        /// </summary>
        /// <summary>
        /// <returns>
        /// The index where the item should be inserted to remain sorted
        /// from lowest to highest.
        /// </returns>
        public static int RightwiseBinarySearch<T>(
            this IList<T> list,
            T item,
            IComparer<T> comparer
        )
        {
            int lo = 0;
            int hi = list.Count;

            for (uint i = 0; i < 999; i++)
            {
                int difference = hi - lo;

                if (difference == 0)
                    break;

                int mi = lo + difference / 2;

                if (comparer.Compare(item, list[mi]) < 0)
                {
                    hi = mi;
                    continue;
                }

                lo = mi + 1;
            }

            return hi;
        }

        public static Vector2[] Donut(
            int points = 17,
            float innerRadius = 0.1f,
            float outerRadius = 0.5f,
            float innerRadians = Mathf.PI * 2f,
            float outerRadians = Mathf.PI * 2f,
            float offsetRadian = 0f
        )
        {
            if (points == 0)
                return new Vector2[0];

            Vector2[] result = new Vector2[points * 2];
            int max = points - 1;
            float innerOffset = offsetRadian + (PI2 - innerRadians) * 0.5f;
            float outerOffset = offsetRadian + (PI2 - outerRadians) * 0.5f;

            for (int i = 0; i < points; i++)
            {
                float inner = innerOffset + innerRadians * i / max;
                float outer = outerOffset + outerRadians * (max - i) / max;

                result[i] = new(
                    Mathf.Cos(inner) * innerRadius,
                    Mathf.Sin(inner) * innerRadius
                );

                result[i + points] = new(
                    Mathf.Cos(outer) * outerRadius,
                    Mathf.Sin(outer) * outerRadius
                );
            }

            return result;
        }

        /// <summary>
        /// Like `IEnumerable<Number>.Sum()`,
        /// but multiplies instead of adding.
        /// </summary>
        public static float Diminish(
            this IEnumerable<float> enumerable,
            float initial_value = 1f
        )
        {
            foreach (float value in enumerable)
                if (initial_value != 0f)
                    initial_value *= value;
                else
                    break;

            return initial_value;
        }

        public static bool MaxConsecutive(
            this IEnumerable<int> enumerable,
            out int value,
            int step = 1,
            int start = 1
        )
        {
            value = start;
            bool started = false;

            foreach (int item in enumerable)
                if (started)
                {
                    int next = item;

                    if (next != value + step)
                        break;

                    value = next;
                }
                else if (value == item)
                    started = true;
                else
                    break;

            return started;
        }

        public static int MaxConsecutive(
            this IEnumerable<int> enumerable,
            int step = 1,
            int start = 1,
            int @default = 1
        ) =>
            MaxConsecutive(enumerable, out int value, step, start)
                ? value
                : @default;

        public static Vector2 RandomDirection
        {
            get
            {
                float v = UnityEngine.Random.value * Mathf.PI * 2f;
                return new(Mathf.Cos(v), Mathf.Sin(v));
            }
        }

        public static IEnumerable<IEnumerable<Vector3>> Cluster(
            Vector3[] vectors,
            float maxDistance
        )
        {
            Dictionary<int, HashSet<int>> clusters = new();
            // Get squared distance.
            maxDistance *= maxDistance;

            for (int x = 0; x < vectors.Length; x++)
            {
                if (!clusters.TryGetValue(x, out HashSet<int> list))
                    clusters[x] = list = new() { x };

                for (int y = 0; y < vectors.Length; y++)
                {
                    if (x == y || list.Contains(y))
                        continue;

                    bool flag0 = list.Any(i =>
                        vectors[i].SquareLength(vectors[y]) <= maxDistance
                    );

                    if (!flag0)
                        continue;

                    list.Add(y);
                    clusters[y] = list;
                }
            }

            return clusters
                .Values.Distinct()
                .Select(x => x.Select(y => vectors[y]));
        }

        /// <summary>
        /// Roll until there is nothing left or no points left.
        /// <br/>
        /// This may become an infinite loop.
        /// </summary>
        /// <param name="pointsPredicate">
        /// When chosen,
        /// this is the value that is deducted to the total points.
        /// </param>
        /// <param name="retainPredicate">
        /// When `false`,
        /// removes the item from the list.
        /// </param>
        /// <param name="weightPredicate">
        /// When using the weighted distribution,
        /// this is the value that is being compared.
        /// </param>
        public static IEnumerable<T> PointDistribution<T>(
            this IEnumerable<T> items,
            Func<T, float> pointsPredicate,
            Func<T, float> weightPredicate,
            Func<T, bool> retainPredicate,
            float points,
            bool noDuplicate = true
        )
        {
            Tuple<float, float, T> Selector(T item) =>
                new(pointsPredicate(item), weightPredicate(item), item);

            List<Tuple<float, float, T>> sortedItems = items
                .Select(Selector)
                .OrderBy(v => v.Item1)
                .ToList();

            while (sortedItems.Count > 0 && sortedItems[0].Item1 <= points)
            {
                if (retainPredicate != null)
                    sortedItems.RemoveAll(v => !retainPredicate(v.Item3));

                // Get rid of items that are too expensive, by points.
                while (sortedItems.Count > 0)
                {
                    int index = sortedItems.Count - 1;

                    if (sortedItems[index].Item1 <= points)
                        break;

                    sortedItems.RemoveAt(index);
                }

                if (sortedItems.Count == 0)
                    // Not enough points.
                    yield break;

                bool ok = WeightedDistribution(sortedItems, v => v.Item2)
                    .TryFirst(out Tuple<float, float, T> item);

                if (!ok)
                    // Something went wrong.
                    yield break;

                points -= item.Item1;

                if (noDuplicate)
                    sortedItems.Remove(item);

                yield return item.Item3;
            }
        }

        public static IEnumerable<T> WeightedDistribution<T>(
            this IEnumerable<T> items,
            Func<T, float> weightPredicate,
            uint maxRoll = 100,
            bool oncePerItem = false
        )
        {
            List<(T, float)> values = new();
            float max = 0f;

            foreach (T item in items)
            {
                float weight = weightPredicate(item);
                max += weight;
                values.Add((item, weight));
            }

            if (values.Count == 0)
                yield break;

            for (; maxRoll > 0; maxRoll--)
            {
                if (values.Count == 0)
                    break;

                float value = UnityEngine.Random.value * max;
                int index = 0;

                foreach ((T item, float weight) in values)
                {
                    if (value <= weight)
                    {
                        yield return item;
                        break;
                    }

                    value -= weight;
                    index++;
                }

                if (oncePerItem)
                    values.RemoveAt(index);
            }
        }

        /// <summary>
        /// Check if the given number can be found in the array or
        /// is contained within any of the given range values.
        /// Example; "9, 4 ~ 7, 10"
        /// Number must be 9, any number between 4 to 7 (inclusive,) or 10.
        /// </summary>
        public static bool IsContained(float value, params string[] texts)
        {
            foreach (string text in texts)
            foreach (string range in text.Split(','))
            {
                List<float> values = new();

                // Take no more than 2 numbers.
                foreach (string number in range.Split('~').Take(2))
                    if (float.TryParse(number, out float result))
                        values.Add(result);

                if (values.Count == 0)
                    // Empty.
                    continue;

                if (values.Count == 1 && value == values[0])
                    // Exact.
                    return true;

                if (value >= values[0] && value <= values[1])
                    // Range.
                    return true;
            }

            return false;
        }

        public static float[] Floats(this string text)
        {
            MatchCollection matches = NUMBERS.Matches(text);
            float[] result = new float[matches.Count];

            for (int i = 0; i < matches.Count; i++)
                result[i] = matches[i].Value.Float();

            return result;
        }

        public static RangeInt[] ToRangeInts(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return new RangeInt[0];

            List<RangeInt> ranges = new();

            foreach (string range in text.Split(','))
            {
                List<int> values = new();

                // Take no more than 2 numbers.
                foreach (string number in range.Split('~').Take(2))
                    if (int.TryParse(number, out int result))
                        values.Add(result);

                switch (values.Count)
                {
                    case 1:
                        // Exact.
                        ranges.Add(new() { start = values[0], length = 0 });
                        break;
                    case 2:
                        // Range.
                        ranges.Add(
                            new()
                            {
                                start = values[0],
                                length = values[1] - values[0]
                            }
                        );
                        break;
                }
            }

            return ranges.ToArray();
        }

        /// <summary>
        /// Removes a random value and returns it.
        /// </summary>
        public static T RandomPop<T>(this List<T> list)
        {
            if (list.IsNullOrEmpty())
                return default;

            int index = UnityEngine.Random.Range(0, list.Count);
            T value = list[index];
            list.RemoveAt(index);
            return value;
        }

        /// <summary>
        /// Returns a random integer from one of the given ranges.
        /// Inclusive.
        /// </summary>
        public static int RandomInt(params RangeInt[] ranges)
        {
            if (ranges.Length == 0)
                return 0;

            RangeInt range =
                ranges.Length > 1
                    ? ranges[UnityEngine.Random.Range(0, ranges.Length)]
                    : ranges[0];

            return UnityEngine.Random.Range(range.start, range.end + 1);
        }

        /// <summary>
        /// If the value is within the start
        /// and end of the range (inclusive.)
        /// </summary>
        public static bool Contains(this RangeInt range, int value) =>
            value >= range.start && value <= range.end;

        public static bool Contains(this RangeInt[] ranges, int value)
        {
            foreach (RangeInt range in ranges)
                if (range.Contains(value))
                    return true;

            return false;
        }

        public static Vector3 Floor(this Vector3 v) =>
            new(Mathf.Floor(v.x), Mathf.Floor(v.y), Mathf.Floor(v.z));

        /// <summary>
        /// Get the difference between two normal vectors.
        /// Parameters are assumed to be normal vectors.
        /// Result ranges from 0f to 4f.
        /// </summary>
        public static float NormalDifference(this Vector2 a, Vector2 b) =>
            Mathf.Pow(a.Length(b), 2f);

        /// <summary>
        /// Get direction from a to b.
        /// </summary>
        public static Vector2 Towards(this Vector2 a, Vector2 b) =>
            (b - a).normalized;

        public static Vector3 Towards(this Vector3 a, Vector3 b) =>
            (b - a).normalized;

        public static Vector2 Towards(this Vector3 a, Vector2 b) =>
            (b - ((Vector2)a)).normalized;

        public static Vector2 Towards(this Vector2 a, Vector3 b) =>
            (((Vector2)b) - a).normalized;

        public static float Radians(this Vector2 v) => Mathf.Atan2(v.y, v.x);

        /// <summary>
        /// Get distance between a and b.
        /// </summary>
        public static float Length(this float a, float b) => Mathf.Abs(b - a);

        /// <summary>
        /// Get distance between a and b.
        /// </summary>
        public static float Length(this Vector2 a, Vector2 b) =>
            (b - a).magnitude;

        public static float SquareLength(this Vector2 a, Vector2 b) =>
            (b - a).sqrMagnitude;

        /// <summary>
        /// Get distance between a and b.
        /// </summary>
        public static float Length(this Vector3 a, Vector3 b) =>
            (b - a).magnitude;

        public static float SquareLength(this Vector3 a, Vector3 b) =>
            (b - a).sqrMagnitude;

        /// <summary>
        /// Create a Vector2 with a Vector3's x and z.
        /// </summary>
        public static Vector2 XZ(this Vector3 v3) => new(v3.x, v3.z);

        /// <summary>
        /// Wrap angle between 0f to 360f.
        /// </summary>
        public static float W360(this float a) =>
            a < 0f ? 360f + a % 360f : a % 360f;

        /// <summary>
        /// Radians to degrees.
        /// </summary>
        public static float R2D(this float r) => r * Mathf.Rad2Deg;

        /// <summary>
        /// Degrees to radians.
        /// </summary>
        public static float D2R(this float d) => d * Mathf.Deg2Rad;

        /// <summary>
        /// Rotate angle from a to b by adding a fixed amount.
        /// </summary>
        public static float RotateAngleTo(this float a, float b, float rate)
        {
            float next = Mathf.DeltaAngle(a, b);

            if (Mathf.Abs(next) <= rate)
                return b;

            return next > 0f ? a + rate : a - rate;
        }

        /// <summary>
        /// Get direction in X-axis.
        /// </summary>
        public static int TowardsX(this Vector2 a, Vector2 b) =>
            a.x > b.x ? -1 : 1;

        public static Quaternion LookQuaternion(this Vector2 direction) =>
            Quaternion.Euler(
                0f,
                0f,
                Mathf.Atan2(direction.y, direction.x).R2D()
            );

        /// <summary>
        /// Inclusive.
        /// </summary>
        public static bool Between(
            this float value,
            float smaller,
            float bigger
        ) => value >= smaller && value <= bigger;

        public static float NormalizeBetween(
            this float value,
            float smaller,
            float bigger
        ) => (value - smaller) / (bigger - smaller);
    }
}
