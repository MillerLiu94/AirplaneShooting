# Feature Specification: 飛機射擊遊戲 (Airplane Shooting Game)

**Feature Branch**: `001-airplane-shooting-game`

**Created**: 2026-06-07

**Status**: Draft

**Input**: User description (detailed game design with Panel workflow, enemy waves, multiplayer via Host-Client)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 單人模式遊玩 (Priority: P1)

玩家從主選單進入單人模式，在戰場上操控飛機擊落敵機賺取分數，並在生命歸零時看到 Game Over 畫面。

**Why this priority**: 單人模式是整個遊戲的核心體驗，所有其他功能（雙人、連線）都建立在單人模式的遊戲引擎之上，必須最先完成。

**Independent Test**: 玩家可以從主選單點擊「單人模式」按鈕，直接進入遊戲畫面，使用 WASD 移動、空白鍵射擊，確認敵機生成、分數計算、生命扣減與 Game Over 流程完整可跑。

**Acceptance Scenarios**:

1. **Given** 玩家在主選單畫面，**When** 點擊「單人模式」按鈕，**Then** 畫面切換至遊戲戰場，Game Loop 啟動
2. **Given** 玩家在遊戲中按下 WASD，**When** 按鍵持續按住，**Then** 飛機朝對應方向連續移動
3. **Given** 玩家在遊戲中按下空白鍵，**When** 距離上次射擊超過 300ms，**Then** 發射一發子彈
4. **Given** 玩家射擊擊中敵機，**When** 敵機血量歸零，**Then** 播放爆炸動畫、增加對應分數、敵機消失
5. **Given** 玩家被敵機或敵方子彈擊中，**When** 生命值扣至 0，**Then** 顯示 Game Over 畫面、遊戲結束

---

### User Story 2 - 雙人連線房間設定 (Priority: P2)

玩家選擇雙人模式後，進入連線設定大廳，選擇擔任 Host 或 Client，輸入對應的網路參數並成功建立連線。

**Why this priority**: 雙人模式需要先有連線基礎建設才能進行，是 P3 的前置條件。

**Independent Test**: 在一台電腦選擇 Host（顯示 IP 與 Port 設定），在另一台電腦選擇 Client 並填入 Host 的 IP 與 Port，按下確認後雙方握手成功並跳轉至遊戲畫面。

**Acceptance Scenarios**:

1. **Given** 玩家在主選單點擊「雙人模式」，**When** 畫面切換，**Then** 顯示房間設定畫面，含 Host/Client 兩個 RadioButton
2. **Given** 玩家選擇 Host，**When** 切換完成，**Then** 顯示本機 IP 與 Port 輸入欄位
3. **Given** 玩家選擇 Client，**When** 切換完成，**Then** 顯示 IP 輸入欄位供輸入 Host 位址
4. **Given** 雙方參數填寫完畢，**When** 點擊確認按鈕，**Then** 連線握手成功，雙方跳轉至遊戲畫面

---

### User Story 3 - 雙人合作遊玩 (Priority: P3)

兩名玩家在不同電腦上，透過 Host-Client 架構在同一戰場畫面中合作射擊敵機。

**Why this priority**: 依賴 P1 的遊戲引擎與 P2 的連線基礎建設，是最複雜的功能。

**Independent Test**: Host 玩家與 Client 玩家完成連線握手後，雙方同時進入遊戲畫面，各自操控自己的飛機，敵機與分數由 Host 統一管理，雙方畫面同步。

**Acceptance Scenarios**:

1. **Given** 雙方已完成連線握手並進入遊戲，**When** 雙方各自使用 WASD+空白鍵操控，**Then** 兩台飛機在同一畫面中各自獨立移動與射擊
2. **Given** Host 端遊戲引擎生成敵機與計算碰撞，**When** 任一玩家擊中敵機，**Then** 雙方畫面同步顯示敵機扣血/爆炸/分數變化
3. **Given** 任一玩家被擊中生命歸零，**When** Game Over 觸發，**Then** 雙方畫面同步顯示 Game Over

---

### Edge Cases

- 玩家在單人模式中達到極高分數（如 10000 分以上），生成節奏與敵機速度已達上限，系統維持穩定不崩潰
- Client 在遊戲中途斷線，Host 端偵測到連線中斷，以單機模式繼續或暫停遊戲
- Host 在遊戲中途斷線，Client 端偵測到連線逾時，顯示連線中斷訊息
- 玩家在 Room Setting 輸入無效的 IP 位址或 Port，系統顯示錯誤提示而非崩潰
- 玩家選擇 Client 但沒有 Host 在監聽，連線請求逾時並顯示提示

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: 主選單 Panel MUST 包含背景無限捲動動畫、最高分數顯示、單人模式與雙人模式按鈕
- **FR-002**: 系統 MUST 支援從主選單點擊單人模式按鈕後，直接切換至遊戲戰場 Panel
- **FR-003**: 系統 MUST 支援從主選單點擊雙人模式按鈕後，先切換至連線設定 Panel
- **FR-004**: 連線設定 Panel MUST 提供 Host 與 Client 兩種角色選擇（RadioButton）
- **FR-005**: 選擇 Host 時 MUST 顯示本機 IP 位址與 Port 輸入欄位
- **FR-006**: 選擇 Client 時 MUST 顯示目標 Host 的 IP 位址輸入欄位
- **FR-007**: 系統 MUST 支援兩階段 UDP 握手（JOIN_REQ → JOIN_ACCEPT）確認連線建立
- **FR-008**: 遊戲戰場 Panel MUST 支援鍵盤 WASD 控制飛機移動
- **FR-009**: 遊戲戰場 Panel MUST 支援空白鍵發射子彈，射擊間隔為 300ms
- **FR-010**: 系統 MUST 支援三種敵機類型：Scout（1 血 / 100 分）、Fighter（3 血 / 250 分）、Tank（5 血 / 500 分）
- **FR-011**: 敵機 MUST 從畫面頂端外側（Y = -40，X 隨機）滑入畫面戰鬥區域，約 0.5 秒完成
- **FR-012**: 敵機生成 MUST 採用分波次系統：每波連續生成 N 隻（N = floor(分數/1000) + 2，上限 7），每隻間隔 0.3 秒
- **FR-013**: 波與波之間 MUST 有間隔時間（基礎 3 秒，每 2000 分縮短 0.3 秒，最低 1 秒）
- **FR-014**: 敵機移動速度 MUST 隨分數動態增加（基礎 2px/frame，每 2000 分增加 10%，最高 6px/frame）
- **FR-015**: 敵機類型比例 MUST 隨分數動態變化：低分區以 Scout 為主，5000 分以上三種趨近均勻
- **FR-016**: 系統 MUST 支援敵機朝玩家方向射擊（3000 分以上觸發，發射機率隨分數遞增）
- **FR-017**: 玩家初始生命值 MUST 為 3 條，被敵機或敵方子彈擊中扣 1 條
- **FR-018**: 生命歸零時 MUST 顯示 Game Over 畫面
- **FR-019**: 敵機血量歸零時 MUST 播放爆炸動畫並增加對應分數
- **FR-020**: 最高分數 MUST 被持久化儲存（跨遊戲工作階段）
- **FR-021**: 雙人模式中 Host MUST 擁有世界權威，負責所有敵機生成、碰撞判定與分數計算
- **FR-022**: 雙人模式中 Client MUST 僅發送玩家輸入（WASD+空白鍵），接收 Host 的 GameState 進行渲染
- **FR-023**: 雙人模式中 Host 與 Client 的畫面 MUST 保持同步（同一 GameState 驅動繪圖）

### Key Entities *(include if feature involves data)*

- **Player**: 代表一名玩家，包含位置座標 (X, Y)、剩餘生命值 (Lives, 初始 3)、目前分數 (Score)、玩家識別碼 (PlayerID, Host=0, Client=1)
- **Enemy**: 代表一架敵機，包含類型 (Scout/Fighter/Tank)、當前血量 (HP)、位置座標 (X, Y)、移動速度、狀態 (滑入中/戰鬥中/爆炸中/消滅)
- **Bullet**: 代表一發子彈，包含位置座標 (X, Y)、移動方向、擁有者 (Player/Enemy)
- **GameState**: 代表世界狀態快照，包含所有 Player 位置/生命/分數、所有 Enemy 位置/血量/狀態、所有 Bullet 位置、當前波次資訊、遊戲是否結束

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 單人模式從啟動到進入遊戲戰場（點擊按鈕至畫面出現）耗時低於 1 秒
- **SC-002**: 遊戲運行時幀率穩定在 50-60 FPS，不因敵機數量增加而明顯卡頓
- **SC-003**: 玩家從接觸遊戲到理解基本操作（移動 + 射擊）不需額外教學，直覺可上手
- **SC-004**: 雙人模式從輸入 IP/PORT 到連線成功進入遊戲，耗時低於 5 秒（區域網路環境）
- **SC-005**: Host 與 Client 的遊戲畫面延遲低於 200ms（區域網路環境）
- **SC-006**: 動態難度機制讓玩家在 3 分鐘內明顯感受到壓力上升（敵機速度加快、數量增加）
- **SC-007**: 最高分數在遊戲結束後被正確儲存，下次啟動主選單時正確顯示

## Assumptions

- 遊戲運行的兩台電腦位於同一區域網路（LAN），網路延遲低
- 玩家使用標準鍵盤（WASD 鍵正常運作），不考慮特殊鍵盤佈局
- 主選單的最高分數儲存於本地端檔案，不涉及遠端資料庫
- 爆炸動畫以基本圖形（圓形擴散或矩形縮放）實現，不追求精細特效
- 遊戲視窗固定為 1024x768，不支援視窗大小調整
- 美術資源在初期開發階段使用基本幾何圖形代替，後續可替換為圖片
- 不支援遊戲暫停功能（沒有 Pause 選項）
- 敵方子彈僅由部分敵機發射（3000 分以上觸發），並非所有敵機皆可射擊
