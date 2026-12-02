using System;
using System.Collections.Generic;
using System.Text;

namespace ShiftClock.Content.Scripts
{
	using UnityEngine;
	using UnityEngine.UI;

	public class SegmentedDonut : MaskableGraphic
	{
		[System.Serializable]
		public class Segment
		{
			public Segment(float p, Color c) { percentage = p; color = c; }
			public float percentage;
			public Color color;
		}

		[SerializeField] private Segment[] segments = [new(40, Color.red), new(30, Color.yellow), new(20, Color.green), new(10, Color.blue)];

		[SerializeField] private float radius = 53f;
		[SerializeField] private float thickness = 8f;
		[SerializeField] private float segmentSpacing = 2f;
		[SerializeField] private float outlineThickness = 1f;
		[SerializeField] private float startOffset = 25; //night offset

		#region ui test setters
		public float StartOffset
		{
			get => startOffset;
			set
			{
				startOffset = value;
				SetVerticesDirty();
			}
		}

		public float OutlineThickness
		{
			get => outlineThickness;
			set
			{
				outlineThickness = value;
				SetVerticesDirty();
			}
		}

		public float Radius
		{
			get { return radius; }
			set
			{
				radius = value;
				SetVerticesDirty();
			}
		}
		public float Thickness
		{
			get { return thickness; }
			set => SetThickness(value);
		}
		public float SegmentSpacing
		{
			get { return segmentSpacing; }
			set
			{
				segmentSpacing = value;
				SetVerticesDirty();
			}
		}
		#endregion
		public void SetSegment(int index, float percentage)
		{
			if (index < 0 || index >= segments.Length)
				return;

			segments[index].percentage = percentage;
			SetVerticesDirty();
		}

		public void SetSegmentColor(int index, Color color)
		{
			if (index < 0 || index >= segments.Length)
				return;

			segments[index].color = color;
			SetVerticesDirty();
		}

		public void SetSegments(Segment[] newSegments)
		{
			segments = newSegments;
			SetVerticesDirty();
		}

		public void SetThickness(float value)
		{
			thickness = value;
			SetVerticesDirty();
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();

			float totalPercentage = 0f;

			foreach (var segment in segments)
				totalPercentage += Mathf.Max(0f, segment.percentage);

			if (totalPercentage <= 0f)
				return;

			float currentAngle = startOffset * 3.6f;

			foreach (var segment in segments)
			{
				float percentage = Mathf.Max(0f, segment.percentage);
				float angle = percentage / totalPercentage * 360f;

				AddSegment(vh, currentAngle, angle, segment.color);
				currentAngle += angle;
			}
		}

		private void AddSegment(VertexHelper vh, float startAngle, float angle, Color color)
		{
			float innerRadius = Mathf.Max(0f, radius - thickness);

			float adjustedStart = startAngle + segmentSpacing * 0.5f;
			float adjustedEnd = startAngle + angle - segmentSpacing * 0.5f;

			if (adjustedEnd <= adjustedStart)
				return;

			int steps = Mathf.Max(1, Mathf.CeilToInt((adjustedEnd - adjustedStart) / 1f));

			// Draw outline first
			AddSegmentGeometry(
				vh,
				adjustedStart - segmentSpacing * 0.5f,
				adjustedEnd + segmentSpacing * 0.5f,
				steps,
				radius + outlineThickness,
				Mathf.Max(0f, innerRadius - outlineThickness),
				Color.black
			);

			// Draw colored segment on top
			AddSegmentGeometry(
				vh,
				adjustedStart,
				adjustedEnd,
				steps,
				radius,
				innerRadius,
				color
			);
		}
		private void AddSegmentGeometry(VertexHelper vh, float startAngle, float endAngle, int steps, float outerRadius, float innerRadius, Color color)
		{
			int startIndex = vh.currentVertCount;

			for (int i = 0; i <= steps; i++)
			{
				float t = i / (float)steps;
				float radians = Mathf.Deg2Rad * Mathf.Lerp(startAngle, endAngle, t);

				Vector2 direction = new(Mathf.Cos(radians), Mathf.Sin(radians));

				AddVertex(vh, direction * outerRadius, color);
				AddVertex(vh, direction * innerRadius, color);
			}

			for (int i = 0; i < steps; i++)
			{
				int index = startIndex + i * 2;

				vh.AddTriangle(index, index + 1, index + 2);
				vh.AddTriangle(index + 1, index + 3, index + 2);
			}
		}

		private void AddVertex(VertexHelper vh, Vector2 position, Color color)
		{
			UIVertex vertex = UIVertex.simpleVert;
			vertex.position = position;
			vertex.color = color;

			vh.AddVert(vertex);
		}
	}
}
