// @ts-nocheck
// "Guess who?" quiz: 5 rounds, up to 3 clues each, fewer clues = more points.

function shuffle(list) {
    const a = [...list];
    for (let i = a.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [a[i], a[j]] = [a[j], a[i]];
    }
    return a;
}

// Hides the answer's name, and each word of it, inside a clue.
function mask(text, name) {
    const words = [name, ...name.split(/[^\p{L}\p{N}-]+/u).filter(w => w.length > 2 && w.toLowerCase() !== 'the')];
    const pattern = words.map(w => w.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')).join('|');
    return text.replace(new RegExp('(?<![\\p{L}\\p{N}])(' + pattern + ')(?![\\p{L}\\p{N}])', 'giu'), '???');
}

// Only entries with a description and at least 3 others in their category can be asked.
function buildRounds(entries, count) {
    const same = e => entries.filter(o => o.category === e.category && o.id !== e.id);
    return shuffle(entries.filter(e => e.description && same(e).length >= 3))
        .slice(0, count)
        .map(answer => ({ answer, options: shuffle([answer, ...shuffle(same(answer)).slice(0, 3)]) }));
}

async function startQuiz() {
    const root = document.getElementById('quiz');
    if (!root) return;

    const response = await fetch('/Preview/Entries');
    if (!response.ok) { root.textContent = 'The quiz could not load.'; return; }
    const entries = await response.json();

    function add(tag, className, text, parent = root) {
        const el = document.createElement(tag);
        el.className = className;
        el.textContent = text;
        parent.appendChild(el);
        return el;
    }

    function play() {
        const rounds = buildRounds(entries, 5);
        let index = 0;
        let score = 0;
        if (!rounds.length) { root.textContent = 'Add descriptions to more entries to play.'; return; }

        function showRound() {
            const { answer, options } = rounds[index];
            const label = { Game: 'Platform', Character: 'Affiliation' }[answer.category] || 'First appeared in';
            const clues = [
                answer.category + ' · ' + label + ': ' + mask(answer.platform || 'unknown', answer.name),
                'Year: ' + answer.year,
                mask(answer.description, answer.name)
            ];
            let shown = 0;

            root.textContent = '';
            add('p', 'text-secondary', `Question ${index + 1} of ${rounds.length} · Score ${score}`);
            const list = add('div', 'mb-3', '');
            const more = add('button', 'btn btn-outline-light btn-sm mb-3', 'Show another clue');
            const buttons = add('div', 'd-grid gap-2', '');

            function reveal() {
                add('p', '', clues[shown++], list);
                more.hidden = shown === clues.length;
            }
            more.onclick = reveal;
            reveal();

            for (const option of options) {
                const button = add('button', 'btn btn-outline-danger text-light', option.name, buttons);
                button.onclick = () => {
                    const points = option.id === answer.id ? 4 - shown : 0;
                    score += points;
                    more.hidden = true;
                    [...buttons.children].forEach((b, i) => {
                        b.disabled = true;
                        if (options[i].id === answer.id) b.className = 'btn btn-success';
                    });
                    if (!points) button.className = 'btn btn-danger';
                    add('p', 'mt-3 fw-bold', points ? `Correct! +${points}` : `Wrong, it was ${answer.name}.`);
                    const next = add('button', 'btn btn-light', index + 1 < rounds.length ? 'Next' : 'See score');
                    next.onclick = () => { index++; index < rounds.length ? showRound() : showScore(); };
                    next.focus();
                };
            }
        }

        function showScore() {
            root.textContent = '';
            add('h2', '', `You scored ${score} of ${rounds.length * 3}`);
            const list = add('ul', 'list-unstyled my-3', '');
            for (const { answer } of rounds) {
                const link = add('a', 'link-light', answer.name, add('li', '', '', list));
                link.href = '/Home/Details/' + answer.id;
            }
            add('button', 'btn btn-danger', 'Play again').onclick = play;
        }

        showRound();
    }

    play();
}

if (typeof document !== 'undefined') startQuiz();
if (typeof module !== 'undefined') module.exports = { mask, buildRounds };
