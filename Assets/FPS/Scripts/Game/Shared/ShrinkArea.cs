using System.Collections;
using System.Collections.Generic;
using Unity.FPS.Game;
using UnityEngine;

public class ShrinkArea : DamageArea
{
    public override void InflictDamageInArea(float damage, Vector3 center, LayerMask layers,
            QueryTriggerInteraction interaction, GameObject owner)
        {
            Dictionary<Transform, Shrinkable> uniqueScaledTransforms = new Dictionary<Transform, Shrinkable>();

            // Create a collection of unique health components that would be damaged in the area of effect (in order to avoid damaging a same entity multiple times)
            Collider[] affectedColliders = Physics.OverlapSphere(center, AreaOfEffectDistance, layers, interaction);
            foreach (var coll in affectedColliders)
            {
                Shrinkable shrinkable = coll.GetComponent<Shrinkable>();
                if (shrinkable)
                {
                    Transform transform = shrinkable.transform;
                    if (transform && !uniqueScaledTransforms.ContainsKey(transform))
                    {
                        uniqueScaledTransforms.Add(transform, shrinkable);
                    }
                }
            }

            // Apply shrink/wumbo
            foreach (Shrinkable uniqueDamageable in uniqueScaledTransforms.Values)
            {
                uniqueDamageable.Scale(damage);
            }
        }
}
