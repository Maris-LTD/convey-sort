using System.Collections.Generic;
using UnityEngine;
using VCGame.Common.Pooling;

namespace VcGame.Gameplay
{
    public class HolderView : MonoBehaviour
    {
        [SerializeField] private MoverView moverViewPrefab;
        [SerializeField] private List<Transform> slots;

        private ISpawner _spawner;

        public Transform GetSlot(int i)
        {
            return slots[i];
        }

        public void Bind(Holder holder)
        {
            var posData = holder.Data.position;
            transform.position = new Vector3(posData.x, posData.y, posData.z);
            transform.rotation = Quaternion.Euler(0, 0, holder.Data.rotation);

            for (int i = 0; i < holder.Movers.Count; i++)
            {
                var moverView = GetMoverViewInstance(i);
                moverView.Bind(holder.Movers[i]);
            }
        }

        private MoverView GetMoverViewInstance(int index)
        {
            Transform slot = GetSlot(index);
            if (_spawner != null)
            {
                var go = _spawner.Spawn(moverViewPrefab.gameObject, slot.position, slot.rotation, slot);
                return go.GetComponent<MoverView>();
            }
            else
            {
                return Instantiate(moverViewPrefab, slot.position, slot.rotation, slot);
            }
        }
        
        #region Logging

        private void OnDrawGizmos()
        {
            int count = 0;
            foreach (Transform child in slots)
            {
                Gizmos.color = Color.red;
                count++;
                Gizmos.DrawSphere(child.position, 0.05f * count);
            }
        }

        #endregion
    }
}