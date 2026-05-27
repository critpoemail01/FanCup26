
document.addEventListener('DOMContentLoaded', () => {
  const i18n = {
    en: {
      'nav.home': 'Home',
      'nav.how': 'How it works',
      'nav.rankings': 'Rankings',
      'nav.map': 'Map',
      'nav.about': 'About',
      'auth.login': 'Log in',
      'auth.register': 'Register',
      'auth.google': 'Continue with Google',
      'auth.apple': 'Continue with Apple',
      'common.countries': 'Countries',
      'common.noBetting': 'No betting',
      'country.brazil': 'Brazil',
      'country.spain': 'Spain',
      'country.france': 'France',
      'country.germany': 'Germany',
      'country.england': 'England',
      'country.italy': 'Italy',
      'country.netherlands': 'Netherlands',
      'country.usa': 'United States',
      'home.hero.title': 'Your passion.<br>Your team.<br><span class="green">Your cup.</span>',
      'home.hero.lead': 'A global football prediction community for fans everywhere. Compete with friends, climb international rankings and represent your country after creating your account.',
      'home.feature.global.title': 'Global by default',
      'home.feature.global.body': 'Everyone starts in the same international competition. Your country is selected during registration.',
      'home.feature.global.cta': 'How it works',
      'home.feature.rankings.title': 'Global rankings',
      'home.feature.rankings.cta': 'See scoring',
      'home.feature.friends.title': 'Compete with friends',
      'home.feature.friends.body': 'Create duels, compare predictions and discover who really understands football. The game is better when shared.',
      'home.feature.friends.cta': 'Create account',
      'home.marketing.label': 'For football fans worldwide',
      'home.marketing.title': 'Turn football knowledge into points, rankings and friendly competition.',
      'home.marketing.body': 'FanCup26 is simple: create an account, choose your country, make predictions and challenge friends. No betting, no monetary prizes: just social competition, pride and public proof.',
      'home.marketing.free.title': 'Free',
      'home.marketing.free.body': 'Join without paying and play for pride.',
      'home.marketing.global.title': 'Global',
      'home.marketing.global.body': 'Fans from every country compete in one shared stage.',
      'home.marketing.clear.title': 'Clear',
      'home.marketing.clear.body': 'Simple rules, visible scoring and public rankings.',
      'home.bottom.claim': 'One global competition. Every fan, every country, every match.',
      'how.title': 'HOW IT <span class="green">WORKS</span>',
      'how.subtitle': 'Five simple steps. One global competition.<br>Your passion. Your team. One cup.',
      'how.step1.title': 'Create your account',
      'how.step1.body': 'Sign in with Google or Apple and join the global fan community.',
      'how.step2.title': 'Predict winner and score',
      'how.step2.body': 'For each match, start with the essentials: who wins and the final score.',
      'how.step3.title': 'Open match details',
      'how.step3.body': 'Want to go deeper? Predict cards, corners, penalties, shots, passes and more.',
      'how.step4.title': 'Score points and climb',
      'how.step4.body': 'Every correct pick counts for your global ranking, your national ranking and your country.',
      'how.step5.title': 'Share and challenge',
      'how.step5.body': 'Create duels, invite friends and turn every match into a social contest.',
      'how.notice.label': 'Fair play',
      'how.notice.title': 'No betting. No monetary prizes.',
      'how.notice.body': 'The goal is to compete through pride, knowledge and social proof. Every point counts for you, your friends and your country.',
      'how.notice.point1': 'National pride',
      'how.notice.point2': 'Public ranking',
      'how.notice.point3': 'Friend challenges',
      'rankings.title': 'FEATURED<br><span class="green">RANKINGS</span>',
      'rankings.subtitle': 'Compete, score points and help your country climb the world ranking.<br><strong class="green">Every point counts. Every fan makes a difference.</strong>',
      'rankings.badge.free': '100% free',
      'rankings.badge.community': 'Global community',
      'rankings.badge.emotion': 'Emotion in every match',
      'rankings.viewAll': 'View all',
      'rankings.countries.title': 'Top countries',
      'rankings.countries.subtitle': 'The countries scoring the most points',
      'rankings.countries.cta': 'See full country ranking',
      'rankings.fans.title': 'Top global fans',
      'rankings.fans.subtitle': 'The fans scoring the most points worldwide',
      'rankings.fans.cta': 'See full fan ranking',
      'rankings.friends.title': 'Top friends',
      'rankings.friends.subtitle': 'Compete with people you know',
      'rankings.friends.cta': 'See full friends ranking',
      'rankings.goal.label': 'The goal',
      'rankings.goal.body': 'Join in, challenge friends and help your country reach the top of the world.',
      'rankings.countryTarget': '<b class="green">YOUR COUNTRY</b><br>The top is the target.',
      'about.title': 'FANCUP26.<br><span class="green">PASSION, COMPETITION<br>AND NATIONAL PRIDE.</span>',
      'about.subtitle': 'FanCup26 is a social football prediction competition.<br>Represent your country, compete with friends and challenge fans worldwide.<br>No betting. No material prizes. Just you, your knowledge and your passion.',
      'about.prize': 'The real prize? Helping your country rise and earning celebration rights against friends and rivals.',
      'about.mission.title': 'Mission',
      'about.mission.body': 'Unite football fans in a fair, simple competition driven by pride.',
      'about.mission.point1': 'Represent your country with identity',
      'about.mission.point2': 'Compete with friends and rivals',
      'about.mission.point3': 'Join a global community',
      'about.scoring.title': 'How scoring<br>works',
      'about.scoring.body': 'Predict results and score points based on the accuracy of your predictions.',
      'about.scoring.point1': 'Exact result <b class="green">+3 pts</b>',
      'about.scoring.point2': 'Correct outcome <b class="green">+2 pts</b>',
      'about.scoring.point3': 'Goal difference <b class="green">+1 pt</b>',
      'about.scoring.point4': 'Harder picks, more value',
      'about.fair.title': 'Fair play',
      'about.fair.body': 'No betting and no shortcuts. Results depend on knowledge, consistency and fair play.',
      'about.fair.point1': 'Clear rules for everyone',
      'about.fair.point2': 'Detection systems protect the competition',
      'about.fair.point3': 'Everyone starts from the same side',
      'about.community.title': 'Global<br>community',
      'about.community.body': 'Fans from many countries, public rankings and challenges between friends.',
      'about.community.point1': 'Country and global rankings',
      'about.community.point2': 'Duels between friends',
      'about.community.point3': 'Special events',
      'about.community.point4': 'Share, talk and celebrate',
      'about.footer.title': 'No betting. No material prizes.',
      'about.footer.body': 'The prize is seeing your country at the top and becoming the best among friends and the world.',
      'login.visual.title': 'Log in.<br>Predict.<br><span class="green">Compete.</span>',
      'login.visual.body': 'Access your account to continue predictions, duels and global rankings.',
      'login.card.label': 'Account access',
      'login.card.title': 'Log in to FanCup26',
      'login.card.body': 'Use Google or Apple. There is no FanCup26 password to manage.',
      'login.meta.secure': 'Secure login',
      'login.meta.social': 'Social account',
      'login.legal': 'By logging in, you accept the Terms and Privacy Policy.',
      'login.noAccount': 'No account yet?',
      'register.visual.label': 'Global entry',
      'register.visual.title': 'Create an account.<br>Enter the<br><span class="green">competition.</span>',
      'register.visual.body': 'Fast registration with Google or Apple. Country selection happens in the next step.',
      'register.proof.methods': 'Secure methods',
      'register.proof.countries': 'Active countries',
      'register.card.label': 'New account',
      'register.card.title': 'Start on FanCup26',
      'register.card.body': 'Choose Google or Apple to create your account. Then define the country you will represent.',
      'register.meta.secure': 'Secure registration',
      'register.meta.noForms': 'No forms',
      'register.meta.countryAfter': 'Country after',
      'register.legal': 'By creating an account, you accept the Terms and Privacy Policy.',
      'register.hasAccount': 'Already have an account?',
      'countryFlow.newAccount': 'New account',
      'countryFlow.title': 'WHAT IS YOUR <span class="green">COUNTRY?</span>',
      'countryFlow.subtitle': 'Choose the national team you will represent in every competition.',
      'countryFlow.search': 'Search country...',
      'countryFlow.info': 'Every point you score helps your country<br>climb the world ranking.',
      'countryFlow.confirm': 'Confirm country',
      'map.title': 'PAGE <span class="green">MAP</span>',
      'map.label': 'Public pages',
      'map.heading': 'Entry, explanation, rankings and authentication.',
      'map.point.public': 'Landing, how it works, rankings and about.',
      'map.point.auth': 'Login, registration, recovery and country choice.',
      'map.point.app': 'Logged-in area with dashboard and tools.'
    },
    pt: {
      'nav.home': 'In&iacute;cio',
      'nav.how': 'Como funciona',
      'nav.rankings': 'Rankings',
      'nav.map': 'Mapa',
      'nav.about': 'Sobre',
      'auth.login': 'Entrar',
      'auth.register': 'Registar',
      'auth.google': 'Continuar com Google',
      'auth.apple': 'Continuar com Apple',
      'common.countries': 'Pa&iacute;ses',
      'common.noBetting': 'Sem apostas',
      'country.brazil': 'Brasil',
      'country.spain': 'Espanha',
      'country.france': 'Fran&ccedil;a',
      'country.germany': 'Alemanha',
      'country.england': 'Inglaterra',
      'country.italy': 'It&aacute;lia',
      'country.netherlands': 'Holanda',
      'country.usa': 'Estados Unidos',
      'home.hero.title': 'A tua paix&atilde;o.<br>A tua equipa.<br><span class="green">A tua ta&ccedil;a.</span>',
      'home.hero.lead': 'Uma comunidade global de previs&otilde;es de futebol para f&atilde;s em todo o mundo. Compete com amigos, sobe nos rankings internacionais e representa o teu pa&iacute;s depois de criares conta.',
      'home.feature.global.title': 'Global por defeito',
      'home.feature.global.body': 'Todos come&ccedil;am na mesma competi&ccedil;&atilde;o internacional. O teu pa&iacute;s &eacute; escolhido durante o registo.',
      'home.feature.global.cta': 'Como funciona',
      'home.feature.rankings.title': 'Rankings globais',
      'home.feature.rankings.cta': 'Ver pontua&ccedil;&atilde;o',
      'home.feature.friends.title': 'Compete com amigos',
      'home.feature.friends.body': 'Cria duelos, compara previs&otilde;es e descobre quem percebe mesmo de futebol. O jogo &eacute; melhor quando &eacute; partilhado.',
      'home.feature.friends.cta': 'Criar conta',
      'home.marketing.label': 'Para f&atilde;s de futebol em todo o mundo',
      'home.marketing.title': 'Transforma conhecimento de futebol em pontos, rankings e competi&ccedil;&atilde;o entre amigos.',
      'home.marketing.body': 'FanCup26 &eacute; simples: cria conta, escolhe o teu pa&iacute;s, faz previs&otilde;es e desafia amigos. Sem apostas, sem pr&eacute;mios monet&aacute;rios: apenas competi&ccedil;&atilde;o social, orgulho e prova p&uacute;blica.',
      'home.marketing.free.title': 'Gratuito',
      'home.marketing.free.body': 'Entra sem pagar e joga por orgulho.',
      'home.marketing.global.title': 'Global',
      'home.marketing.global.body': 'F&atilde;s de todos os pa&iacute;ses competem no mesmo palco.',
      'home.marketing.clear.title': 'Claro',
      'home.marketing.clear.body': 'Regras simples, pontua&ccedil;&atilde;o vis&iacute;vel e rankings p&uacute;blicos.',
      'home.bottom.claim': 'Uma competi&ccedil;&atilde;o global. Todos os f&atilde;s, todos os pa&iacute;ses, todos os jogos.',
      'how.title': 'COMO <span class="green">FUNCIONA</span>',
      'how.subtitle': 'Cinco passos simples. Uma competi&ccedil;&atilde;o global.<br>A tua paix&atilde;o. A tua equipa. Uma s&oacute; ta&ccedil;a.',
      'how.step1.title': 'Cria a tua conta',
      'how.step1.body': 'Entra com Google ou Apple e junta-te &agrave; comunidade global de f&atilde;s.',
      'how.step2.title': 'Prev&ecirc; vencedor e resultado',
      'how.step2.body': 'Em cada jogo, come&ccedil;as pelo essencial: quem vence e qual &eacute; o resultado.',
      'how.step3.title': 'Abre o detalhe do jogo',
      'how.step3.body': 'Queres arriscar mais? Prev&ecirc; cart&otilde;es, cantos, pen&aacute;ltis, remates, passes e outros dados.',
      'how.step4.title': 'Soma pontos e sobe',
      'how.step4.body': 'Cada acerto conta para o teu ranking global, para o teu ranking nacional e para o teu pa&iacute;s.',
      'how.step5.title': 'Partilha e desafia',
      'how.step5.body': 'Cria duelos, convida amigos e transforma cada jogo numa disputa social.',
      'how.notice.label': 'Jogo limpo',
      'how.notice.title': 'Sem apostas. Sem pr&eacute;mios monet&aacute;rios.',
      'how.notice.body': 'O objetivo &eacute; competir por orgulho, conhecimento e prova social. Cada ponto conta para ti, para os teus amigos e para a tua sele&ccedil;&atilde;o.',
      'how.notice.point1': 'Orgulho nacional',
      'how.notice.point2': 'Ranking p&uacute;blico',
      'how.notice.point3': 'Desafios entre amigos',
      'rankings.title': 'RANKINGS<br><span class="green">EM DESTAQUE</span>',
      'rankings.subtitle': 'Compete, soma pontos e ajuda a tua sele&ccedil;&atilde;o a subir no ranking mundial.<br><strong class="green">Cada ponto conta. Cada f&atilde; faz a diferen&ccedil;a.</strong>',
      'rankings.badge.free': '100% gratuito',
      'rankings.badge.community': 'Comunidade global',
      'rankings.badge.emotion': 'Emo&ccedil;&atilde;o em cada jogo',
      'rankings.viewAll': 'Ver todos',
      'rankings.countries.title': 'Top pa&iacute;ses',
      'rankings.countries.subtitle': 'As sele&ccedil;&otilde;es que mais somam pontos',
      'rankings.countries.cta': 'Ver ranking completo de pa&iacute;ses',
      'rankings.fans.title': 'Top f&atilde;s globais',
      'rankings.fans.subtitle': 'Os f&atilde;s que mais pontuam no mundo',
      'rankings.fans.cta': 'Ver ranking completo de f&atilde;s',
      'rankings.friends.title': 'Top amigos',
      'rankings.friends.subtitle': 'Compete com quem conheces',
      'rankings.friends.cta': 'Ver ranking completo de amigos',
      'rankings.goal.label': 'O objetivo',
      'rankings.goal.body': 'Participa, desafia amigos e ajuda a tua sele&ccedil;&atilde;o a chegar ao topo do mundo.',
      'rankings.countryTarget': '<b class="green">A TUA SELE&Ccedil;&Atilde;O</b><br>O topo &eacute; o alvo.',
      'about.title': 'FANCUP26.<br><span class="green">PAIX&Atilde;O, COMPETI&Ccedil;&Atilde;O<br>E ORGULHO NACIONAL.</span>',
      'about.subtitle': 'FanCup26 &eacute; uma competi&ccedil;&atilde;o social de previs&otilde;es de futebol.<br>Representa o teu pa&iacute;s, compete com amigos e desafia f&atilde;s de todo o mundo.<br>Sem apostas. Sem pr&eacute;mios materiais. S&oacute; tu, o teu conhecimento e a tua paix&atilde;o.',
      'about.prize': 'O verdadeiro pr&eacute;mio? Ver a tua sele&ccedil;&atilde;o subir e ganhar direitos de celebra&ccedil;&atilde;o contra amigos e rivais.',
      'about.mission.title': 'Miss&atilde;o',
      'about.mission.body': 'Unir f&atilde;s de futebol numa competi&ccedil;&atilde;o justa, simples e movida por orgulho.',
      'about.mission.point1': 'Representa o teu pa&iacute;s com identidade',
      'about.mission.point2': 'Compete com amigos e rivais',
      'about.mission.point3': 'Faz parte de uma comunidade global',
      'about.scoring.title': 'Como nasce<br>a pontua&ccedil;&atilde;o',
      'about.scoring.body': 'Prev&ecirc; resultados e soma pontos com base na precis&atilde;o das tuas previs&otilde;es.',
      'about.scoring.point1': 'Resultado exato <b class="green">+3 pts</b>',
      'about.scoring.point2': 'Resultado correto <b class="green">+2 pts</b>',
      'about.scoring.point3': 'Diferen&ccedil;a de golos <b class="green">+1 pt</b>',
      'about.scoring.point4': 'Mais dif&iacute;cil, mais valor',
      'about.fair.title': 'Jogo limpo',
      'about.fair.body': 'Sem apostas e sem atalhos. O resultado depende de conhecimento, consist&ecirc;ncia e fair play.',
      'about.fair.point1': 'Regras claras para todos',
      'about.fair.point2': 'Sistemas de dete&ccedil;&atilde;o protegem a competi&ccedil;&atilde;o',
      'about.fair.point3': 'Todos come&ccedil;am do mesmo lado',
      'about.community.title': 'Comunidade<br>global',
      'about.community.body': 'F&atilde;s de v&aacute;rios pa&iacute;ses, rankings p&uacute;blicos e desafios entre amigos.',
      'about.community.point1': 'Rankings por pa&iacute;s e globais',
      'about.community.point2': 'Duelos entre amigos',
      'about.community.point3': 'Eventos especiais',
      'about.community.point4': 'Partilha, conversa e celebra',
      'about.footer.title': 'Sem apostas. Sem pr&eacute;mios materiais.',
      'about.footer.body': 'O pr&eacute;mio &eacute; ver o teu pa&iacute;s no topo e ser o melhor entre amigos e o mundo.',
      'login.visual.title': 'Entra.<br>Prev&ecirc;.<br><span class="green">Compete.</span>',
      'login.visual.body': 'Acede &agrave; tua conta para continuar previs&otilde;es, duelos e rankings globais.',
      'login.card.label': 'Acesso &agrave; conta',
      'login.card.title': 'Entrar no FanCup26',
      'login.card.body': 'Usa Google ou Apple. N&atilde;o h&aacute; palavra-passe FanCup26 para gerir.',
      'login.meta.secure': 'Login seguro',
      'login.meta.social': 'Conta social',
      'login.legal': 'Ao entrar, aceitas os Termos e a Pol&iacute;tica de Privacidade.',
      'login.noAccount': 'Ainda n&atilde;o tens conta?',
      'register.visual.label': 'Entrada global',
      'register.visual.title': 'Cria conta.<br>Entra na<br><span class="green">competi&ccedil;&atilde;o.</span>',
      'register.visual.body': 'Registo r&aacute;pido com Google ou Apple. A escolha do pa&iacute;s acontece no passo seguinte.',
      'register.proof.methods': 'M&eacute;todos seguros',
      'register.proof.countries': 'Pa&iacute;ses ativos',
      'register.card.label': 'Conta nova',
      'register.card.title': 'Come&ccedil;ar no FanCup26',
      'register.card.body': 'Escolhe Google ou Apple para criar conta. Depois defines o pa&iacute;s que vais representar.',
      'register.meta.secure': 'Registo seguro',
      'register.meta.noForms': 'Sem formul&aacute;rios',
      'register.meta.countryAfter': 'Escolha do pa&iacute;s depois',
      'register.legal': 'Ao criar conta, aceitas os Termos e a Pol&iacute;tica de Privacidade.',
      'register.hasAccount': 'J&aacute; tens conta?',
      'countryFlow.newAccount': 'Conta nova',
      'countryFlow.title': 'QUAL &Eacute; O TEU <span class="green">PA&Iacute;S?</span>',
      'countryFlow.subtitle': 'Escolhe a sele&ccedil;&atilde;o que vais representar em todas as competi&ccedil;&otilde;es.',
      'countryFlow.search': 'Pesquisar pa&iacute;s...',
      'countryFlow.info': 'Cada ponto teu ajuda o teu pa&iacute;s<br>a subir no ranking mundial.',
      'countryFlow.confirm': 'Confirmar pa&iacute;s',
      'map.title': 'MAPA DAS <span class="green">P&Aacute;GINAS</span>',
      'map.label': 'P&aacute;ginas p&uacute;blicas',
      'map.heading': 'Entrada, explica&ccedil;&atilde;o, rankings e autentica&ccedil;&atilde;o.',
      'map.point.public': 'Landing, como funciona, rankings e sobre.',
      'map.point.auth': 'Login, registo, recupera&ccedil;&atilde;o e escolha de pa&iacute;s.',
      'map.point.app': '&Aacute;rea logada com dashboard e ferramentas.'
    }
  };

  const pageTitles = {
    en: {
      '01_landing_page.html': 'Home \u00b7 FanCup26',
      '02_como_funciona.html': 'How it works \u00b7 FanCup26',
      '03_rankings_publicos.html': 'Rankings \u00b7 FanCup26',
      '04_sobre.html': 'About \u00b7 FanCup26',
      '05_entrar_login.html': 'Log in \u00b7 FanCup26',
      '06_registar.html': 'Register \u00b7 FanCup26',
      '08_escolher_pais.html': 'Choose country \u00b7 FanCup26',
      'mapa.html': 'Map \u00b7 FanCup26'
    },
    pt: {
      '01_landing_page.html': 'In\u00edcio \u00b7 FanCup26',
      '02_como_funciona.html': 'Como funciona \u00b7 FanCup26',
      '03_rankings_publicos.html': 'Rankings \u00b7 FanCup26',
      '04_sobre.html': 'Sobre \u00b7 FanCup26',
      '05_entrar_login.html': 'Entrar \u00b7 FanCup26',
      '06_registar.html': 'Registar \u00b7 FanCup26',
      '08_escolher_pais.html': 'Escolher pa\u00eds \u00b7 FanCup26',
      'mapa.html': 'Mapa \u00b7 FanCup26'
    }
  };

  const detectLocale = () => {
    const forced = new URLSearchParams(window.location.search).get('lang');
    if (forced && forced.toLowerCase().startsWith('pt')) return 'pt';
    if (forced && forced.toLowerCase().startsWith('en')) return 'en';
    const browserLanguages = navigator.languages?.length ? navigator.languages : [navigator.language || 'en'];
    return browserLanguages.some(lang => /^pt(?:-|$)/i.test(lang)) ? 'pt' : 'en';
  };

  const locale = detectLocale();
  const dict = i18n[locale] || i18n.en;
  document.documentElement.lang = locale === 'pt' ? 'pt-PT' : 'en';
  document.body.dataset.locale = locale;
  document.querySelectorAll('[data-i18n]').forEach(el => {
    const value = dict[el.dataset.i18n];
    if (value) el.innerHTML = value;
  });
  const pageName = window.location.pathname.split('/').pop() || '01_landing_page.html';
  if (pageTitles[locale]?.[pageName]) document.title = pageTitles[locale][pageName];

  const burger = document.querySelector('[data-menu]');
  const nav = document.querySelector('.public-nav');
  if (burger && nav) burger.addEventListener('click', () => nav.classList.toggle('open'));
  document.querySelectorAll('.pick,.filter,.tab,.country-option').forEach(el => {
    el.addEventListener('click', () => {
      const parent = el.closest('.pick-row,.segmented,.filterbar,.tabbar,.country-grid');
      if(parent){ parent.querySelectorAll('.active').forEach(x => x.classList.remove('active')); el.classList.add('active'); }
    });
  });

  document.querySelectorAll('[data-activity-tab]').forEach(button => {
    button.addEventListener('click', () => {
      const board = button.closest('.activity-board');
      if (!board) return;
      const target = button.dataset.activityTab;
      board.querySelectorAll('[data-activity-tab]').forEach(tab => {
        const isActive = tab === button;
        tab.classList.toggle('active', isActive);
        tab.setAttribute('aria-selected', String(isActive));
      });
      board.querySelectorAll('[data-activity-panel]').forEach(panel => {
        const isActive = panel.dataset.activityPanel === target;
        panel.classList.toggle('active', isActive);
        panel.hidden = !isActive;
      });
    });
  });

  const countryHome = document.body.classList.contains('country-gated-home');
  if (countryHome) {
    const countries = {
      pt: { name: 'Portugal', flag: 'assets/img/flag-portugal.png', rank: '#3', points: '64.320', fans: '18.240' },
      br: { name: 'Brasil', flag: 'assets/img/flag-brazil.png', rank: '#1', points: '70.480', fans: '22.910' },
      es: { name: 'Espanha', flag: 'assets/img/flag-spain.png', rank: '#2', points: '65.210', fans: '19.840' },
      ar: { name: 'Argentina', flag: 'assets/img/flag-argentina.png', rank: '#4', points: '52.810', fans: '16.320' },
      fr: { name: 'Fran\u00e7a', flag: 'assets/img/flag-france.png', rank: '#5', points: '41.980', fans: '13.700' },
      de: { name: 'Alemanha', flag: 'assets/img/flag-germany.png', rank: '#6', points: '39.750', fans: '12.880' }
    };
    let pendingCountry = localStorage.getItem('fancup26Country') || 'pt';

    const applyCountry = (key, selected) => {
      const country = countries[key] || countries.pt;
      pendingCountry = key;
      document.querySelectorAll('[data-country-name]').forEach(el => { el.textContent = country.name; });
      document.querySelectorAll('[data-country-rank]').forEach(el => { el.textContent = country.rank; });
      document.querySelectorAll('[data-country-points]').forEach(el => { el.textContent = country.points; });
      document.querySelectorAll('[data-country-fans]').forEach(el => { el.textContent = country.fans; });
      document.querySelectorAll('[data-country-flag]').forEach(el => {
        el.setAttribute('src', country.flag);
        el.setAttribute('alt', country.name);
      });
      document.querySelectorAll('[data-home-country]').forEach(el => el.classList.toggle('active', el.dataset.homeCountry === key));
      if (selected) {
        localStorage.setItem('fancup26Country', key);
        document.body.classList.add('country-selected');
      }
    };

    applyCountry(pendingCountry, !!localStorage.getItem('fancup26Country'));

    document.querySelectorAll('[data-home-country]').forEach(el => {
      el.addEventListener('click', () => applyCountry(el.dataset.homeCountry, false));
    });

    document.querySelectorAll('[data-enter-country]').forEach(el => {
      el.addEventListener('click', () => {
        applyCountry(pendingCountry, true);
        window.scrollTo({ top: 0, behavior: 'smooth' });
      });
    });

    document.querySelectorAll('[data-reset-country]').forEach(el => {
      el.addEventListener('click', event => {
        event.preventDefault();
        localStorage.removeItem('fancup26Country');
        document.body.classList.remove('country-selected');
        document.querySelector('#selecionar-pais')?.scrollIntoView({ behavior: 'smooth', block: 'start' });
      });
    });
  }
});
