// 역할: 맵에 미리 놓이는 오브젝트 칸으로, 런타임에 동작 프리팹(GridObject)을 생성한다.
// 의존: TileBase(상속), GridObject, MapRoot
// Tile Palette로 칠하며, 타일은 그림을 표시하지 않고 실행 중에 생성된 프리팹이 그린다.

using UnityEngine;
using UnityEngine.Tilemaps;

namespace Pioneer.Objects
{
    // 미리 놓인 오브젝트 타일
    [CreateAssetMenu(menuName = "Pioneer/Object Tile")]
    public class ObjectTile : TileBase
    {
        [SerializeField] private Sprite _sprite;
        [SerializeField] private GridObject _objectPrefab;

        public Sprite Sprite => _sprite;
        public GridObject ObjectPrefab => _objectPrefab;

        // 타일의 표시 설정과 생성할 프리팹을 지정한다
        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            // 프리팹이 그리므로 타일 스프라이트를 비워 이중 표시를 막는다
            tileData.sprite = null;
            tileData.color = Color.white;
            tileData.transform = Matrix4x4.identity;
            tileData.colliderType = Tile.ColliderType.None;
            tileData.gameObject = _objectPrefab != null ? _objectPrefab.gameObject : null;
            tileData.flags = TileFlags.LockTransform | TileFlags.InstantiateGameObjectRuntimeOnly;
        }

        // 생성된 프리팹을 맵과 칸에 연결한다
        public override bool StartUp(Vector3Int position, ITilemap tilemap, GameObject go)
        {
            if (!Application.isPlaying || go == null) return true;

            MapRoot map = go.GetComponentInParent<MapRoot>();
            GridObject gridObject = go.GetComponent<GridObject>();
            if (map == null || gridObject == null)
            {
                Debug.LogError($"[ObjectTile] {name}: MapRoot 또는 GridObject를 찾지 못했습니다. ({position})");
                return false;
            }

            gridObject.Initialize(map, position, map.IsPlacedByPlayer(position));
            return true;
        }
    }
}
