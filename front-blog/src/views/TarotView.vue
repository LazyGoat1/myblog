<script setup lang="ts">
import { computed, ref, reactive, onMounted } from 'vue'
import { TAROT_DECK, type TarotCard } from '../data/tarot-cards'

// =====  数据  =====
const spreads = [
  { key: 'single', icon: '🃏', name: '单张牌', desc: '快速指引 · 每日一抽', count: 1, labels: ['今日指引'] },
  { key: 'three', icon: '🎴', name: '三张牌', desc: '过去 · 现在 · 未来', count: 3, labels: ['过去', '现在', '未来'] },
  { key: 'celtic', icon: '✧', name: '凯尔特十字', desc: '十张牌 · 深度解读', count: 10, labels: ['现状', '阻碍', '过去', '未来', '目标', '近未来', '态度', '环境', '希望', '结果'] },
  { key: 'lovers', icon: '💕', name: '恋情牌阵', desc: '感情 · 关系走向', count: 5, labels: ['你', '对方', '关系现状', '挑战', '未来走向'] },
]

type Section = 'divine' | 'encyclopedia'
const activeSection = ref<Section>('divine')
const currentSpread = ref('single')
const pickedCards = ref<{ card: TarotCard; reversed: boolean }[]>([])
const showResult = ref(false)
const encyclopediaFilter = ref('all')
const modalCard = ref<TarotCard | null>(null)

// 已完成的牌阵 { single: cards, three: cards, celtic: cards, lovers: cards }
const completed = reactive<Record<string, { card: TarotCard; reversed: boolean }[] | null>>({
  single: null, three: null, celtic: null, lovers: null,
})

const todayKey = `tarot_${new Date().toISOString().slice(0, 10)}` // tarot_2026-06-23

function shuffle<T>(arr: T[]): T[] { const a = [...arr]; for (let i = a.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1)); [a[i], a[j]] = [a[j], a[i]]; } return a }
const shuffledPool = ref(shuffle(TAROT_DECK))
function shufflePool() { shuffledPool.value = shuffle(TAROT_DECK) }

// ===== 当前牌阵信息 =====
const currentSpreadInfo = computed(() => spreads.find(s => s.key === currentSpread.value)!)
const needPick = computed(() => pickedCards.value.length < currentSpreadInfo.value.count)
const isCompleted = computed(() => completed[currentSpread.value] !== null)

// ===== 选择牌阵 =====
function selectSpread(key: string) {
  currentSpread.value = key
  // 恢复已完成的牌阵结果
  const saved = completed[key]
  if (saved) { pickedCards.value = saved; showResult.value = true }
  else { pickedCards.value = []; showResult.value = false; shufflePool() }
}

// ===== 抽牌 =====
function pickCard(card: TarotCard) {
  if (isCompleted.value) return
  if (pickedCards.value.length >= currentSpreadInfo.value.count) return
  pickedCards.value.push({ card, reversed: Math.random() < 0.3 })
  if (pickedCards.value.length >= currentSpreadInfo.value.count) {
    showResult.value = true
    saveCompleted()
  }
}

// ===== 保存/加载 =====
function saveCompleted() {
  completed[currentSpread.value] = [...pickedCards.value]
  const data: Record<string, any> = {}
  for (const [k, v] of Object.entries(completed)) { if (v) data[k] = v.map(p => ({ id: p.card.id, reversed: p.reversed })) }
  localStorage.setItem(todayKey, JSON.stringify(data))
}

function loadCompleted() {
  try {
    const raw = localStorage.getItem(todayKey)
    if (!raw) return
    const data = JSON.parse(raw)
    for (const [k, v] of Object.entries(data)) {
      if (!v || !Array.isArray(v)) continue
      completed[k] = (v as any[]).map((c: any) => ({ card: TAROT_DECK.find(t => t.id === c.id)!, reversed: c.reversed })).filter((p: any) => p.card)
    }
    // 默认显示第一个未完成的牌阵
    const first = spreads.find(s => !completed[s.key])
    if (first) selectSpread(first.key)
    else selectSpread('single') // 全完成了
  } catch { /* ignore */ }
}

// ===== 清理旧日期的存储 =====
function cleanOldKeys() {
  for (let i = 0; i < localStorage.length; i++) {
    const key = localStorage.key(i)
    if (key?.startsWith('tarot_') && key !== todayKey) { localStorage.removeItem(key); i-- }
  }
}

// ===== 图鉴 =====
const filteredDeck = computed(() => {
  const f = encyclopediaFilter.value
  if (f === 'major') return TAROT_DECK.filter(c => c.arcana === 'major')
  if (f !== 'all') return TAROT_DECK.filter(c => c.suit === f)
  return TAROT_DECK
})

// ===== Toast =====

onMounted(() => { cleanOldKeys(); loadCompleted() })
</script>

<template>
  <div class="tarot-body">
    <header class="tarot-header"><h1>✦ 神秘塔罗 ✦</h1><p class="subtitle">TAROT MYSTIC · 探索命运的指引</p></header>

    <nav class="tarot-nav">
      <button :class="{ active: activeSection === 'divine' }" @click="activeSection = 'divine'">🔮 占卜</button>
      <button :class="{ active: activeSection === 'encyclopedia' }" @click="activeSection = 'encyclopedia'">📖 图鉴</button>
    </nav>

    <main class="tarot-main">
      <!-- ====== 占卜 ====== -->
      <div v-show="activeSection === 'divine'">
        <!-- 牌阵选择 -->
        <div class="spread-grid">
          <div v-for="s in spreads" :key="s.key"
            :class="['spread-card', { selected: currentSpread === s.key }]"
            @click="selectSpread(s.key)">
            <div class="icon">{{ s.icon }}</div>
            <div class="name">{{ s.name }}</div>
            <div class="desc">{{ s.desc }}</div>
            <div v-if="completed[s.key]" class="done-badge">已完成</div>
          </div>
        </div>

        <!-- 已完成提示 -->
        <div v-if="isCompleted" class="done-msg">
          <p>🔮 今天的「{{ currentSpreadInfo.name }}」已经抽过了，结果已固定。明天再来探索新的指引吧。</p>
        </div>

        <!-- 卡牌池 -->
        <div v-if="needPick && !isCompleted" class="card-pick-area">
          <h3 class="pick-hint">请从下方选择 <strong>{{ currentSpreadInfo.count }}</strong> 张牌</h3>
          <div class="card-grid">
            <div v-for="card in shuffledPool" :key="card.id"
              :class="['card', { flipped: pickedCards.some(p => p.card.id === card.id), reversed: pickedCards.some(p => p.card.id === card.id && p.reversed) }]"
              @click="pickCard(card)">
              <div class="card-face card-back"><div class="stars" /><div class="pattern">✧</div></div>
              <div class="card-face card-front">
                <div class="card-symbol">{{ card.symbol }}</div>
                <div class="card-name">{{ card.name }}</div>
                <div class="card-en">{{ card.en }}</div>
                <div class="card-keywords">{{ card.keywords }}</div>
              </div>
            </div>
          </div>
        </div>

        <!-- 结果展示 -->
        <div v-if="showResult && pickedCards.length" class="result-area show">
          <div class="result-cards">
            <div v-for="(p, i) in pickedCards" :key="i" class="result-card-item">
              <div :class="['card', 'flipped', { reversed: p.reversed }]" @click="modalCard = p.card">
                <div class="card-face card-back"><div class="stars" /><div class="pattern">✧</div></div>
                <div class="card-face card-front">
                  <div class="card-symbol">{{ p.card.symbol }}</div>
                  <div class="card-name">{{ p.card.name }}{{ p.reversed ? ' (逆位)' : '' }}</div>
                  <div class="card-en">{{ p.card.en }}</div>
                </div>
              </div>
              <div class="label">{{ currentSpreadInfo.labels[i] || '' }}</div>
            </div>
          </div>
          <div class="interpretation">
            <h3>📜 塔罗解读</h3>
            <div v-for="(p, i) in pickedCards" :key="i" class="card-detail">
              <h4>{{ p.card.symbol }} {{ currentSpreadInfo.labels[i] || '' }} — {{ p.card.name }}{{ p.reversed ? ' (逆位)' : '' }}</h4>
              <p>{{ p.reversed ? p.card.reversed : p.card.meaning }}</p>
            </div>
            <p class="note">以上解读由AI生成，仅供参考。请结合自身实际情况独立思考。</p>
          </div>
        </div>
      </div>

      <!-- ====== 图鉴 ====== -->
      <div v-show="activeSection === 'encyclopedia'">
        <div class="encyclopedia-filters">
          <button v-for="f in [{k:'all',t:'全部'},{k:'major',t:'大阿尔卡纳'},{k:'wands',t:'权杖'},{k:'cups',t:'圣杯'},{k:'swords',t:'宝剑'},{k:'pentacles',t:'星币'}]"
            :key="f.k" :class="{ active: encyclopediaFilter === f.k }" @click="encyclopediaFilter = f.k">{{ f.t }}</button>
        </div>
        <div class="encyclopedia-grid">
          <div v-for="c in filteredDeck" :key="c.id" class="encyclopedia-card" @click="modalCard = c">
            <div class="sym">{{ c.symbol }}</div><div class="nm">{{ c.name }}</div>
            <div style="color:var(--text-dim);font-size:0.7rem;">{{ c.en }}</div>
          </div>
        </div>
      </div>
    </main>

    <!-- 弹窗 -->
    <div v-if="modalCard" class="modal-overlay show" @click.self="modalCard = null">
      <div class="modal">
        <button class="close-btn" @click="modalCard = null">✕</button>
        <div class="card-header"><div class="sym">{{ modalCard.symbol }}</div><h2>{{ modalCard.name }}</h2><div class="en">{{ modalCard.en }}</div></div>
        <div class="meaning-section"><h4>✨ 正位含义</h4><p>{{ modalCard.meaning }}</p></div>
        <div class="meaning-section reversed"><h4>🌑 逆位含义</h4><p>{{ modalCard.reversed }}</p></div>
      </div>
    </div>


  </div>
</template>

<style scoped>
.tarot-body { --bg:#0a0a12;--bg2:#12121f;--bg3:#1a1a2e;--gold:#c9a84c;--gold-light:#e4c76b;--purple:#7b5ea7;--purple-light:#9b7ec7;--text:#d4c5e0;--text-dim:#8a7a9a;--accent:#e05880;--white:#f0e6ff;--card-w:140px;--card-h:230px;--radius:12px;--transition:0.3s cubic-bezier(0.4,0,0.2,1); }
.tarot-body { background:var(--bg);color:var(--text);font-family:'Segoe UI',system-ui,sans-serif;min-height:calc(100vh - 60px);overflow-x:hidden;
  background-image:radial-gradient(ellipse at 20% 20%,rgba(123,94,167,0.08) 0%,transparent 60%),radial-gradient(ellipse at 80% 60%,rgba(201,168,76,0.06) 0%,transparent 60%),radial-gradient(ellipse at 50% 80%,rgba(224,88,128,0.05) 0%,transparent 60%);
  padding-bottom:60px; }
.tarot-header { text-align:center;padding:32px 20px 20px; }
.tarot-header h1 { font-family:Georgia,serif;font-size:2.4rem; background:linear-gradient(135deg,var(--gold),var(--gold-light),var(--gold));-webkit-background-clip:text;-webkit-text-fill-color:transparent;background-clip:text;letter-spacing:4px;margin-bottom:4px; }
.subtitle { color:var(--text-dim);font-size:0.9rem;letter-spacing:2px; }
.tarot-nav { display:flex;justify-content:center;gap:12px;flex-wrap:wrap;padding:0 20px 24px; }
.tarot-nav button { background:var(--bg2);color:var(--text);border:1px solid rgba(201,168,76,0.25);padding:10px 22px;border-radius:24px;cursor:pointer;font-size:0.9rem;transition:var(--transition);letter-spacing:1px; }
.tarot-nav button:hover,.tarot-nav button.active { background:rgba(201,168,76,0.12);border-color:var(--gold);color:var(--gold-light); }
.tarot-nav button.active { box-shadow:0 0 20px rgba(201,168,76,0.12); }
.tarot-main { max-width:1100px;margin:0 auto;padding:0 20px; }
.spread-grid { display:flex;gap:16px;justify-content:center;flex-wrap:wrap;margin-bottom:32px; }
.spread-card { background:var(--bg2);border:1px solid rgba(123,94,167,0.2);border-radius:var(--radius);padding:24px 20px;cursor:pointer;text-align:center;width:180px;transition:var(--transition);position:relative; }
.spread-card:hover { border-color:var(--purple-light);transform:translateY(-2px); }
.spread-card.selected { border-color:var(--gold);box-shadow:0 0 24px rgba(201,168,76,0.15); }
.spread-card .icon { font-size:2rem;margin-bottom:8px; }
.spread-card .name { color:var(--gold-light);font-weight:600;margin-bottom:4px; }
.spread-card .desc { color:var(--text-dim);font-size:0.8rem; }
.done-badge { position:absolute;top:8px;right:8px;background:var(--gold);color:#1a1a1a;font-size:0.7rem;padding:2px 6px;border-radius:8px;font-weight:600; }
.done-msg { text-align:center;background:var(--bg2);border:1px solid var(--gold);border-radius:var(--radius);padding:16px 24px;margin-bottom:24px;color:var(--gold-light);font-size:0.95rem; }
.card-pick-area { text-align:center;margin-bottom:24px; }
.pick-hint { color:var(--text-dim);margin-bottom:16px;font-weight:400;letter-spacing:2px; }
.card-grid { display:flex;flex-wrap:wrap;gap:14px;justify-content:center;padding:0 10px;perspective:1000px; }
.card { width:var(--card-w);height:var(--card-h);position:relative;cursor:pointer;transition:transform 0.6s cubic-bezier(0.4,0,0.2,1),box-shadow var(--transition);transform-style:preserve-3d;border-radius:var(--radius);display:inline-block; }
.card:hover { transform:translateY(-6px); }
.card.flipped { transform:rotateY(180deg);pointer-events:none; }
.card.flipped:hover { transform:rotateY(180deg) translateY(0); }
.card-face { position:absolute;inset:0;border-radius:var(--radius);backface-visibility:hidden;-webkit-backface-visibility:hidden;display:flex;flex-direction:column;align-items:center;justify-content:center;overflow:hidden; }
.card-back { background:linear-gradient(135deg,#1a1040,#2d1b5e,#1a1040);border:2px solid var(--gold);z-index:2; }
.card-back .pattern { font-size:3rem;opacity:0.6;color:var(--gold);text-shadow:0 0 20px rgba(201,168,76,0.4); }
.card-back::before { content:'';position:absolute;inset:6px;border-radius:calc(var(--radius)-2px);border:1px solid rgba(201,168,76,0.35); }
.card-back .stars { position:absolute;inset:0; background:radial-gradient(circle at 30% 20%,rgba(255,255,255,0.08) 1px,transparent 1px),radial-gradient(circle at 70% 30%,rgba(255,255,255,0.06) 1px,transparent 1px),radial-gradient(circle at 20% 70%,rgba(255,255,255,0.07) 1px,transparent 1px),radial-gradient(circle at 60% 80%,rgba(255,255,255,0.05) 1px,transparent 1px),radial-gradient(circle at 80% 50%,rgba(255,255,255,0.06) 1px,transparent 1px); }
.card-front { background:linear-gradient(180deg,#1c1c30,#252540);border:2px solid var(--purple);transform:rotateY(180deg);z-index:2;padding:14px;text-align:center; }
.card-front .card-name { color:var(--gold-light);font-size:0.85rem;font-weight:600;margin-bottom:2px;line-height:1.2; }
.card-front .card-en { color:var(--text-dim);font-size:0.7rem;margin-bottom:8px;letter-spacing:1px; }
.card-front .card-symbol { font-size:2.2rem;margin-bottom:6px; }
.card-front .card-keywords { color:var(--purple-light);font-size:0.7rem;line-height:1.3; }
.card.reversed .card-front { border-color:var(--accent); }
.card.reversed .card-front .card-name { color:var(--accent); }
.result-area { display:none;text-align:center;margin-top:32px; }
.result-area.show { display:block;animation:fadeIn 0.6s ease; }
@keyframes fadeIn { from{opacity:0;transform:translateY(12px);}to{opacity:1;transform:translateY(0);} }
.result-cards { display:flex;gap:20px;justify-content:center;flex-wrap:wrap;margin-bottom:24px; }
.result-card-item { text-align:center; }
.result-card-item .label { color:var(--gold-light);font-size:0.8rem;margin-top:10px;letter-spacing:1px; }
.interpretation { max-width:700px;margin:0 auto;text-align:left;background:var(--bg2);border-radius:var(--radius);padding:24px;border:1px solid rgba(123,94,167,0.2); }
.interpretation h3 { color:var(--gold-light);margin-bottom:16px;font-size:1.1rem;text-align:center; }
.card-detail { margin-bottom:16px;padding-bottom:16px;border-bottom:1px solid rgba(255,255,255,0.06); }
.card-detail:last-child { border-bottom:none;margin-bottom:0;padding-bottom:0; }
.card-detail h4 { color:var(--purple-light);margin-bottom:6px;font-size:0.95rem; }
.card-detail p { color:var(--text);font-size:0.85rem;line-height:1.6; }
.note { color:var(--text-dim);font-size:0.8rem;font-style:italic;margin-top:12px;text-align:center; }
.encyclopedia-filters { display:flex;gap:8px;justify-content:center;flex-wrap:wrap;margin-bottom:24px; }
.encyclopedia-filters button { background:var(--bg2);color:var(--text-dim);border:1px solid rgba(255,255,255,0.06);padding:8px 16px;border-radius:16px;cursor:pointer;font-size:0.8rem;transition:var(--transition); }
.encyclopedia-filters button:hover,.encyclopedia-filters button.active { border-color:var(--purple-light);color:var(--purple-light); }
.encyclopedia-grid { display:grid;grid-template-columns:repeat(auto-fill,minmax(140px,1fr));gap:12px; }
.encyclopedia-card { background:var(--bg2);border:1px solid rgba(255,255,255,0.06);border-radius:var(--radius);padding:16px 10px;text-align:center;cursor:pointer;transition:var(--transition); }
.encyclopedia-card:hover { background:var(--bg3);border-color:var(--purple); }
.encyclopedia-card .sym { font-size:1.6rem;margin-bottom:6px; }
.encyclopedia-card .nm { color:var(--gold-light);font-size:0.8rem;font-weight:500; }
.modal-overlay { display:none;position:fixed;inset:0;z-index:100;background:rgba(0,0,0,0.8);justify-content:center;align-items:center;padding:20px; }
.modal-overlay.show { display:flex; }
.modal { background:var(--bg2);border:1px solid var(--purple);border-radius:16px;max-width:520px;width:100%;max-height:85vh;overflow-y:auto;padding:28px;animation:modalIn 0.3s ease; }
@keyframes modalIn { from{opacity:0;transform:scale(0.95);}to{opacity:1;transform:scale(1);} }
.close-btn { float:right;background:none;border:none;color:var(--text-dim);font-size:1.4rem;cursor:pointer; }
.close-btn:hover { color:var(--accent); }
.modal .card-header { text-align:center;margin-bottom:16px;padding-bottom:16px;border-bottom:1px solid rgba(255,255,255,0.08); }
.modal .card-header .sym { font-size:3rem; }
.modal .card-header h2 { color:var(--gold-light);margin:8px 0 4px; }
.modal .card-header .en { color:var(--text-dim);font-size:0.85rem; }
.meaning-section { margin-top:16px; }
.meaning-section h4 { color:var(--purple-light);margin-bottom:6px;font-size:0.9rem; }
.meaning-section p { color:var(--text);font-size:0.85rem;line-height:1.7; }
.meaning-section.reversed h4 { color:var(--accent); }
.toast { position:fixed;bottom:30px;left:50%;transform:translateX(-50%);z-index:200;background:var(--bg3);color:var(--gold-light);padding:12px 24px;border-radius:24px;border:1px solid var(--gold);font-size:0.85rem;pointer-events:none;opacity:0;transition:opacity 0.3s ease; }
.toast.show { opacity:1; }
@media(max-width:640px) { .tarot-body { --card-w:110px;--card-h:180px; } .tarot-header h1 { font-size:1.6rem; } .card-grid { gap:10px; } .result-cards { gap:12px; } .spread-card { width:140px;padding:16px 12px; } }
</style>
