"""
OVER ROLL Card Candidate Analyzer
Usage: python analyze_cards.py <cards.json>
Output: console report + summary to stdout
"""

import json
import sys
from collections import Counter, defaultdict

def load(path):
    with open(path, encoding='utf-8') as f:
        data = json.load(f)
    return data if isinstance(data, list) else data.get('cards', [])

def analyze(cards):
    total = len(cards)
    approved = [c for c in cards if c.get('reviewStatus') == 'approved']
    rework   = [c for c in cards if c.get('reviewStatus') == 'rework']
    rejected = [c for c in cards if c.get('reviewStatus') == 'rejected']
    pending  = [c for c in cards if c.get('reviewStatus', 'pending') == 'pending']

    print("=" * 60)
    print("OVER ROLL — CARD CANDIDATE ANALYSIS REPORT")
    print("=" * 60)

    # ── Review status ────────────────────────────────────────────
    print(f"\n[REVIEW STATUS]  total={total}")
    print(f"  Approved : {len(approved):>4}  ({100*len(approved)/total:.1f}%)")
    print(f"  Rework   : {len(rework):>4}  ({100*len(rework)/total:.1f}%)")
    print(f"  Rejected : {len(rejected):>4}  ({100*len(rejected)/total:.1f}%)")
    print(f"  Pending  : {len(pending):>4}  ({100*len(pending)/total:.1f}%)")

    # Work on approved pool for analysis
    pool = approved if approved else cards  # fall back to all if nothing approved yet
    pool_label = "approved" if approved else "full pool"
    n = len(pool)
    if n == 0:
        print("\nNo cards to analyze further.")
        return

    print(f"\n[ANALYZING {pool_label.upper()} POOL — {n} cards]")

    # ── Type distribution ────────────────────────────────────────
    types = Counter(c.get('type','?') for c in pool)
    print(f"\n[TYPE DISTRIBUTION]")
    for t, cnt in sorted(types.items(), key=lambda x: -x[1]):
        print(f"  {t:<20} {cnt:>4}  ({100*cnt/n:.1f}%)")

    # ── Rarity distribution ──────────────────────────────────────
    rarities = Counter(c.get('rarity','?') for c in pool)
    rarity_order = ['Common', 'Uncommon', 'Rare', 'Legendary', 'Cursed']
    print(f"\n[RARITY DISTRIBUTION]")
    for r in rarity_order:
        cnt = rarities.get(r, 0)
        bar = '█' * int(cnt / max(1, n) * 40)
        print(f"  {r:<12} {cnt:>4}  {bar}")

    # ── Power distribution ───────────────────────────────────────
    powers = Counter(c.get('estimatedPower', 0) for c in pool)
    print(f"\n[POWER DISTRIBUTION (1=weak, 5=overpowered)]")
    for p in range(1, 6):
        cnt = powers.get(p, 0)
        bar = '█' * int(cnt / max(1, n) * 40)
        print(f"  Power {p} : {cnt:>4}  {bar}")

    # ── Complexity distribution ──────────────────────────────────
    complexities = Counter(c.get('complexity', 0) for c in pool)
    print(f"\n[COMPLEXITY DISTRIBUTION (1=simple, 5=complex)]")
    for cx in range(1, 6):
        cnt = complexities.get(cx, 0)
        bar = '█' * int(cnt / max(1, n) * 40)
        print(f"  Cmplx {cx} : {cnt:>4}  {bar}")

    # ── Archetype coverage ───────────────────────────────────────
    archetype_counts = Counter()
    for c in pool:
        for a in c.get('buildArchetypes', []):
            archetype_counts[a] += 1
    all_archetypes = [
        'LowRoll','HighRoll','Odd','Even','SingleDie','ManyDice',
        'BossSlayer','GoldEconomy','APEngine','RerollControl','FaceCollector',
        'RiskCurse','FirstRoll','LastAP','SameValue','DifferentDice','ShopBuild'
    ]
    print(f"\n[ARCHETYPE COVERAGE]")
    missing = []
    for a in all_archetypes:
        cnt = archetype_counts.get(a, 0)
        flag = '  ' if cnt >= 3 else '! '
        print(f"  {flag}{a:<20} {cnt:>4}")
        if cnt == 0:
            missing.append(a)
    if missing:
        print(f"\n  MISSING ARCHETYPES: {', '.join(missing)}")
    else:
        print(f"\n  All archetypes covered.")

    # ── Risk flags ───────────────────────────────────────────────
    risk_counts = Counter()
    risky_cards = defaultdict(list)
    for c in pool:
        for r in c.get('riskFlags', []):
            risk_counts[r] += 1
            risky_cards[r].append(c.get('id','?'))
    print(f"\n[RISK FLAGS]")
    if risk_counts:
        for r, cnt in sorted(risk_counts.items(), key=lambda x: -x[1]):
            print(f"  ⚠  {r:<30} {cnt:>4} cards")
    else:
        print("  No risk flags in pool.")

    # ── High power without limits ────────────────────────────────
    dangerous = [c for c in pool if c.get('estimatedPower', 0) >= 4 and (c.get('limit','None') == 'None' or not c.get('limit'))]
    print(f"\n[HIGH POWER WITHOUT LIMITS — {len(dangerous)} cards]")
    for c in dangerous[:10]:
        print(f"  {c.get('id','?')} — {c.get('name','?')} (power={c.get('estimatedPower')})")
    if len(dangerous) > 10:
        print(f"  ... and {len(dangerous)-10} more")

    # ── First 30 integration candidates ─────────────────────────
    print(f"\n[RECOMMENDED FIRST 30 FOR UNITY INTEGRATION]")
    print("  Criteria: approved, power 2-3, complexity 1-2, no risk flags")
    candidates = [
        c for c in pool
        if 2 <= c.get('estimatedPower', 0) <= 3
        and c.get('complexity', 5) <= 2
        and not c.get('riskFlags')
    ]
    # Balance across types
    type_quota = {'FaceBuff': 10, 'DieJoker': 10, 'EconomyJoker': 4, 'BossJoker': 3, 'RiskJoker': 3}
    selected = []
    type_seen = Counter()
    for c in candidates:
        t = c.get('type','')
        if type_seen[t] < type_quota.get(t, 5):
            selected.append(c)
            type_seen[t] += 1
        if len(selected) >= 30:
            break
    for i, c in enumerate(selected, 1):
        print(f"  {i:>2}. {c.get('id','?'):<8} {c.get('name','?'):<20} {c.get('type','?')}")
    if len(selected) < 30:
        print(f"  (only {len(selected)} safe candidates found — review more cards)")

    print(f"\n{'='*60}")
    print(f"Analysis complete. Pool: {n} {pool_label} cards.")
    print(f"{'='*60}\n")

if __name__ == '__main__':
    if len(sys.argv) < 2:
        print("Usage: python analyze_cards.py <cards.json>")
        sys.exit(1)
    cards = load(sys.argv[1])
    analyze(cards)
