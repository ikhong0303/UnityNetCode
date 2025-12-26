# Unity NetCode 멀티플레이어 인벤토리 & 거래소 설정 가이드

이 가이드는 Unity NetCode를 사용하여 멀티플레이어 인벤토리 및 거래 시스템을 구현하는 방법을 설명합니다.

## 📋 시스템 개요

- **탑다운 플레이어**: Plane 위에서 이동하는 탑다운 뷰 플레이어
- **아이템 수집**: 맵에 스폰되는 아이템을 플레이어가 수집
- **인벤토리 시스템**: NetworkList를 사용한 동기화된 인벤토리
- **거래소 시스템**: 플레이어 간 아이템 거래 (RPC 기반)
- **UI 시스템**: 인벤토리 UI 및 거래소 UI

## 🎮 Unity 에디터 설정 단계

### 1단계: 새 씬 생성

1. Unity 에디터에서 **File > New Scene** 선택
2. 씬 이름을 `MultiplayerInventoryScene`으로 저장
3. **Assets/Scenes** 폴더에 저장

### 2단계: 기본 환경 구성

#### Plane 생성
1. Hierarchy에서 우클릭 > **3D Object > Plane**
2. Transform 설정:
   - Position: (0, 0, 0)
   - Scale: (2, 1, 2) - 넓은 맵을 원하면 더 크게 설정

#### 조명 설정
1. **GameObject > Light > Directional Light** (이미 있다면 스킵)
2. Rotation: (50, -30, 0)

### 3단계: 아이템 데이터베이스 생성

#### ItemDatabase ScriptableObject 생성
1. **Assets** 폴더에 `Resources` 폴더 생성 (없다면)
2. Resources 폴더 우클릭 > **Create > Inventory > Database**
3. 이름을 `ItemDatabase`로 지정 (정확히 이 이름이어야 함!)

#### 아이템 데이터 생성
1. Assets 폴더 우클릭 > **Create > Inventory > Item**
2. 아이템 설정 예시:
   ```
   Item 1 - 체력 포션
   - Item ID: 1
   - Item Name: "Health Potion"
   - Max Stack Size: 99
   - Sell Price: 10
   ```
3. 여러 개 아이템 생성 (ID: 2, 3, 4...)
4. ItemDatabase를 열고 Items 리스트에 생성한 아이템들 추가

### 4단계: 플레이어 Prefab 설정

#### 플레이어 GameObject 생성
1. Hierarchy에서 우클릭 > **Create Empty**
2. 이름을 `Player`로 변경

#### 플레이어 비주얼 추가
1. Player 자식으로 **3D Object > Capsule** 추가
2. Capsule Transform:
   - Position: (0, 1, 0)
   - Scale: (0.5, 1, 0.5)

#### 플레이어 컴포넌트 추가
1. Player에 다음 컴포넌트 추가:
   - **Rigidbody**
     - Use Gravity: ✓
     - Constraints: Freeze Rotation X, Y, Z 체크
   - **Capsule Collider**
     - Center: (0, 1, 0)
     - Radius: 0.5
     - Height: 2
   - **Network Object**
   - **TopDownPlayerController** (스크립트)
   - **PlayerInventory** (스크립트)
     - Inventory Size: 20
   - **PlayerGold** (스크립트)
   - **PlayerUIManager** (스크립트)
   - **Client Network Transform** (또는 기존 프로젝트의 네트워크 트랜스폼)

2. Player에 Tag 설정:
   - Tag: `Player` (없으면 새로 생성)

#### Player를 Prefab으로 저장
1. Player GameObject를 **Assets/Prefabs** 폴더로 드래그 (폴더 없으면 생성)
2. Hierarchy에서 Player 제거

### 5단계: 아이템 Prefab 설정

#### 아이템 GameObject 생성
1. Hierarchy에서 **3D Object > Sphere** 생성
2. 이름을 `ItemPickup`으로 변경
3. Transform:
   - Position: (0, 0.5, 0)
   - Scale: (0.3, 0.3, 0.3)

#### 아이템 컴포넌트 추가
1. ItemPickup에 다음 컴포넌트 추가:
   - **Sphere Collider**
     - Is Trigger: ✓
   - **Network Object**
   - **ItemPickup** (스크립트)
     - Item ID: 1 (수집할 아이템 ID)
     - Quantity: 1
     - Rotation Speed: 50

2. Material 추가 (선택사항):
   - 노란색 Material 생성하여 적용

#### ItemPickup을 Prefab으로 저장
1. **Assets/Prefabs** 폴더로 드래그
2. Hierarchy에서 ItemPickup 제거

### 6단계: 아이템 스포너 설정

1. Hierarchy에서 **Create Empty**
2. 이름을 `ItemSpawner`로 변경
3. **ItemSpawner** 컴포넌트 추가
   - Item Prefab: ItemPickup Prefab 할당
   - Spawn Interval: 5
   - Spawn Area Min: (-10, 0.5, -10)
   - Spawn Area Max: (10, 0.5, 10)
   - Max Items: 10

### 7단계: 거래소 시스템 설정

1. Hierarchy에서 **Create Empty**
2. 이름을 `TradingSystem`으로 변경
3. **Network Object** 컴포넌트 추가
4. **TradingSystem** 스크립트 추가

### 8단계: UI Canvas 설정

#### Canvas 생성
1. Hierarchy에서 **UI > Canvas** 생성
2. Canvas 설정:
   - Render Mode: Screen Space - Overlay
   - Canvas Scaler:
     - UI Scale Mode: Scale With Screen Size
     - Reference Resolution: 1920x1080

#### 인벤토리 UI 생성

1. Canvas 자식으로 **UI > Panel** 생성, 이름: `InventoryPanel`
2. InventoryPanel 설정:
   - Anchor: Center
   - Width: 800, Height: 600
   - 배경색 설정 (Image 컴포넌트)

3. InventoryPanel 자식으로 **UI > Text - TextMeshPro** 생성: `GoldText`
   - Anchor: Top Left
   - Text: "Gold: 0"

4. InventoryPanel 자식으로 **Create Empty** 생성: `SlotContainer`
   - **Grid Layout Group** 컴포넌트 추가:
     - Cell Size: (100, 100)
     - Spacing: (10, 10)
     - Constraint: Fixed Column Count (5)

5. SlotContainer 자식으로 **UI > Panel** 생성: `InventorySlot` (Prefab용)
   - Width: 100, Height: 100
   - 자식 추가:
     - **UI > Image**: `ItemIcon`
       - Preserve Aspect: ✓
     - **UI > Text - TextMeshPro**: `QuantityText`
       - Anchor: Bottom Right
     - **UI > Button**: `SellButton`
       - Text: "Sell"
   - **InventorySlotUI** 스크립트 추가
   - Prefab으로 저장 후 Hierarchy에서 제거

6. InventoryPanel에 **InventoryUI** 스크립트 추가
   - Inventory Panel: 자기 자신
   - Slot Prefab: InventorySlot Prefab
   - Slot Container: SlotContainer
   - Gold Text: GoldText
   - Toggle Key: I

#### 거래소 UI 생성

1. Canvas 자식으로 **UI > Panel** 생성, 이름: `TradingPanel`
2. TradingPanel 설정:
   - Anchor: Center
   - Width: 900, Height: 700

3. TradingPanel 자식으로 **Create Empty**: `OfferContainer`
   - **Vertical Layout Group** 추가
   - **Content Size Fitter** 추가

4. OfferContainer 자식으로 **UI > Panel** 생성: `TradeOfferUI` (Prefab용)
   - Width: 850, Height: 100
   - **Horizontal Layout Group** 추가
   - 자식 추가:
     - **UI > Image**: `ItemIcon` (Size: 80x80)
     - **UI > Text - TextMeshPro**: `ItemNameText`
     - **UI > Text - TextMeshPro**: `QuantityText`
     - **UI > Text - TextMeshPro**: `PriceText`
     - **UI > Button**: `BuyButton` (Text: "Buy")
     - **UI > Button**: `CancelButton` (Text: "Cancel")
   - **TradeOfferUI** 스크립트 추가
   - Prefab으로 저장 후 제거

5. TradingPanel 자식으로 **UI > Panel** 생성: `SellPanel`
   - Input Field들 추가:
     - **TMP_InputField**: `SlotIndexInput` (placeholder: "Slot Index")
     - **TMP_InputField**: `QuantityInput` (placeholder: "Quantity")
     - **TMP_InputField**: `PriceInput` (placeholder: "Price")
     - **UI > Button**: `CreateOfferButton` (Text: "Create Offer")

6. TradingPanel에 **TradingUI** 스크립트 추가
   - Trading Panel: 자기 자신
   - Offer Prefab: TradeOfferUI Prefab
   - Offer Container: OfferContainer
   - Sell Panel: SellPanel
   - 각 입력 필드와 버튼 할당
   - Toggle Key: T

### 9단계: Network Manager 설정

1. Hierarchy에 NetworkManager GameObject 찾기 (없으면 생성)
2. **Network Manager** 컴포넌트:
   - Player Prefab: Player Prefab 할당

3. **NetworkManager에 등록할 Prefabs**:
   - Network Prefabs List에 추가:
     - Player Prefab
     - ItemPickup Prefab
     - TradingSystem GameObject를 Prefab으로 만들어 추가

### 10단계: 씬에 필수 GameObject 배치

Hierarchy에 다음이 있는지 확인:
- ✓ Plane
- ✓ Directional Light
- ✓ Main Camera (CameraFollow 스크립트 추가 - 기존 프로젝트에서 가져오기)
- ✓ NetworkManager
- ✓ NetworkInitializer (빈 GameObject에 NetworkInitializer 스크립트)
- ✓ ItemSpawner
- ✓ TradingSystem
- ✓ Canvas (인벤토리 UI & 거래소 UI 포함)

## 🎮 테스트 방법

### 로컬 테스트 (ParrelSync 사용)

1. **ParrelSync 설치** (없다면):
   - Package Manager > Add package from git URL
   - `https://github.com/VeriorPies/ParrelSync.git?path=/ParrelSync`

2. **Clone 프로젝트 생성**:
   - ParrelSync > Clones Manager
   - Create new clone

3. **테스트 실행**:
   - 원본 Unity: Play 버튼 클릭 > Host 시작
   - Clone Unity: Play 버튼 클릭 > Client로 접속

### 기능 테스트

1. **아이템 수집**:
   - 플레이어를 움직여 노란 구체(아이템)에 접촉
   - `I` 키를 눌러 인벤토리 확인
   - 아이템이 인벤토리에 추가되었는지 확인

2. **아이템 판매** (NPC에게):
   - 인벤토리 UI에서 "Sell" 버튼 클릭
   - 골드가 증가하는지 확인

3. **플레이어 간 거래**:
   - `T` 키를 눌러 거래소 열기
   - "Create Offer" 버튼으로 판매 등록
     - Slot Index: 인벤토리 슬롯 번호 (0부터 시작)
     - Quantity: 판매할 개수
     - Price: 가격
   - 다른 플레이어는 거래소에서 "Buy" 버튼으로 구매
   - 판매자는 "Cancel" 버튼으로 거래 취소 가능

## 🔧 커스터마이징

### 아이템 추가
1. **Create > Inventory > Item**
2. 고유한 Item ID 설정
3. ItemDatabase에 추가
4. 아이콘 이미지 할당

### 스폰 영역 조정
- ItemSpawner의 Spawn Area Min/Max 값 변경

### 인벤토리 크기 조정
- Player Prefab의 PlayerInventory > Inventory Size 변경
- InventoryUI의 Grid Layout Group > Constraint Count 조정

## ⌨️ 키 바인딩

- **WASD**: 플레이어 이동
- **마우스**: 플레이어 회전
- **I**: 인벤토리 열기/닫기
- **T**: 거래소 열기/닫기

## 🐛 문제 해결

### 아이템이 수집되지 않음
- Player GameObject에 "Player" Tag가 있는지 확인
- ItemPickup Collider가 Trigger로 설정되었는지 확인
- NetworkObject가 Spawn되었는지 확인

### UI가 표시되지 않음
- Canvas가 Scene에 있는지 확인
- PlayerUIManager가 올바르게 연결되었는지 확인
- TextMeshPro가 임포트되었는지 확인

### 거래가 작동하지 않음
- TradingSystem이 NetworkObject로 Spawn되었는지 확인
- Network Prefabs에 모든 Prefab이 등록되었는지 확인

## 📝 추가 개선 사항

- 아이템 아이콘 이미지 추가
- 인벤토리 드래그 앤 드롭 기능
- 아이템 설명 툴팁
- 거래 검색/필터 기능
- 골드 획득 효과음 및 파티클
- 아이템 레어도 시스템

---

**완료!** 이제 Unity NetCode를 사용한 멀티플레이어 인벤토리 및 거래 시스템이 구현되었습니다.
