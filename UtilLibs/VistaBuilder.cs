using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UtilLibs
{
	public class VistaBuilder
	{
		int _layerIndex = 1;
		string _id;
		Vector2 _offset = Vector2.zero, _scale = Vector2.one;
		int STENCIL_REF;
		const float UNDERWATER_VISIBILITY = 0.2f;
		private Queue<(float distance, bool tiling)> _layers = [];
		Shader _parallax, _mask;

		public static VistaBuilder Create(string id)
		{
			var builder = new VistaBuilder();
			builder._id = id;
			builder._layerIndex = -2;
			builder.STENCIL_REF = Math.Abs(id.GetHashCode());
			builder._mask = Shader.Find("Klei/Sprite2DMask");
			builder._parallax = Shader.Find("Unlit/Beached_Parallax");
			SgtLogger.Assert(builder._parallax, "Parallax Shader");
			SgtLogger.Assert(builder._mask, "Mask Shader");
			return builder;
		}
		public VistaBuilder AddLayer(float distanceVal, bool tiling = false)
		{
			_layerIndex--;
			_layers.Enqueue(new(distanceVal, tiling));
			return this;
		}
		public VistaBuilder Scale(Vector2 scale)
		{
			_scale = scale;
			return this;
		}
		public VistaBuilder Offset(Vector2 offset)
		{
			_offset = offset;
			return this;
		}

		private SpriteRenderer CreateChildRenderer(Transform parent, string name)
		{
			GameObject child = new GameObject(name);
			child.transform.SetParent(parent, false);
			return child.AddComponent<SpriteRenderer>();
		}
		private void ConfigureLayerRenderer(SpriteRenderer renderer, (float distance, bool tiling) data)
		{
			renderer.sortingOrder = _layerIndex++;
			renderer.material = new Material(_parallax);
			renderer.material.renderQueue = 3000;
			renderer.material.SetInt("_StencilRef", STENCIL_REF);
			renderer.material.SetFloat("_Distance", data.distance);
			if (data.tiling)
				renderer.material.SetFloat("_TileHorizontally", 1);
			renderer.material.SetFloat("_UnderwaterVisibility", UNDERWATER_VISIBILITY);
		}
		private void ConfigureMaskRenderer(SpriteRenderer mask)
		{

			Material maskMat = new(_mask)
			{
				renderQueue = 2995
			};
			maskMat.SetInt("_StencilRef", STENCIL_REF);
			mask.material = maskMat;
			mask.sortingOrder = _layerIndex++;
		}
		public GameObject Build()
		{
			GameObject vista = new GameObject(_id);

			var bodyMask = CreateChildRenderer(vista.transform, "body");

			Transform body = bodyMask.transform;

			body.localPosition = _offset;
			body.localScale = _scale;

			ConfigureMaskRenderer(bodyMask);
			int count = 0;
			List<SpriteRenderer> layers = [];
			while (_layers.TryDequeue(out var layerData))
			{
				var layer = CreateChildRenderer(body, "layer" + count++);
				ConfigureLayerRenderer(layer, layerData);
				layers.Add(layer);
			}

			var border = CreateChildRenderer(body, "border");
			ConfigureLayerRenderer(border, new(0, false));

			var vistaLayers = vista.gameObject.AddOrGet<VistaLayers>();
			vistaLayers.border = border;
			vistaLayers.mask = bodyMask;
			vistaLayers.layers = layers.ToArray();
			Assets.instance.vistasPrefabs.Add(vista);
			return vista;
		}
	}
}
