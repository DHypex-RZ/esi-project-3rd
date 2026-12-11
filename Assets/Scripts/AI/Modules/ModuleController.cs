using System;
using UnityEngine;

namespace AI.Modules
{
	[Serializable, RequireComponent(typeof(EnemyController))]
	public abstract class ModuleController: MonoBehaviour
	{
		protected EnemyController controller { get; private set; }

		protected virtual void Awake() => controller = GetComponent<EnemyController>();

		protected internal abstract void Upgrade(int times);
	}
}