* {
  box-sizing: border-box;
  margin: 0;
  padding: 0;
}

:root {
  --glass-bg: rgba(255, 255, 255, 0.72);
  --glass-strong: rgba(255, 255, 255, 0.86);
  --glass-border: rgba(255, 255, 255, 0.65);
  --primary: #2563eb;
  --primary-dark: #1d4ed8;
  --success: #059669;
  --danger: #dc2626;
  --text: #0f172a;
  --muted: #475569;
  --radius-sm: 14px;
  --radius-md: 20px;
  --radius-lg: 26px;
  --shadow: 0 14px 34px rgba(15, 23, 42, 0.12);
  --font-display: "Plus Jakarta Sans", "Segoe UI", sans-serif;
  --font-body: "Inter", "Segoe UI", sans-serif;
}

body {
  font-family: var(--font-body);
  background-color: #e2e8f0;
  color: var(--text);
  line-height: 1.55;
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

/* Fundo exclusivo da página principal */
body.pagina-principal {
  background-image:
    linear-gradient(180deg, rgba(241, 245, 249, 0.62) 0%, rgba(226, 232, 240, 0.72) 100%),
    url("https://img.freepik.com/vetores-premium/fundo-cinza-as-melhores-fotos-de-banco-de-imagens-imagens-hd-download-de-papel-de-parede-gratis_703129-300.jpg");
  background-size: cover;
  background-position: center;
  background-attachment: fixed;
  background-repeat: no-repeat;
}

h1, h2, h3, .nav-btn, .btn-sacola, .btn-primary, .btn-success {
  font-family: var(--font-display);
}

.container {
  max-width: 1100px;
  margin: 0 auto;
  padding: 0 1.1rem;
  width: 100%;
}

.hidden {
  display: none !important;
}

/* Cabeçalho com vidro e transparência */
.header {
  background: rgba(15, 23, 42, 0.72);
  backdrop-filter: blur(14px);
  -webkit-backdrop-filter: blur(14px);
  border-bottom: 1px solid rgba(255, 255, 255, 0.18);
  color: #fff;
  padding: 1rem 0;
  position: sticky;
  top: 0;
  z-index: 20;
}

.header-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  flex-wrap: wrap;
}

.brand {
  display: flex;
  align-items: center;
  gap: 0.85rem;
}

.logo {
  width: 48px;
  height: 48px;
  border-radius: 16px;
  background: rgba(255, 255, 255, 0.18);
  border: 1px solid rgba(255, 255, 255, 0.35);
  backdrop-filter: blur(8px);
  color: #ffffff;
  display: grid;
  place-items: center;
  font-weight: 800;
  font-size: 1.15rem;
}

.brand h1 {
  font-size: 1.32rem;
  letter-spacing: -0.02em;
}

.brand p {
  font-size: 0.85rem;
  color: #cbd5e1;
}

.nav {
  display: flex;
  align-items: center;
  gap: 0.6rem;
  flex-wrap: wrap;
}

/* Botões transparentes no topo */
.nav-btn {
  background: rgba(255, 255, 255, 0.12);
  color: #ffffff;
  border: 1px solid rgba(255, 255, 255, 0.32);
  backdrop-filter: blur(8px);
  padding: 0.56rem 1.05rem;
  border-radius: 999px;
  cursor: pointer;
  font-weight: 700;
  text-decoration: none;
  transition: all 0.2s ease;
}

.nav-btn:hover {
  background: rgba(255, 255, 255, 0.24);
  transform: translateY(-1px);
}

.nav-btn.active {
  background: rgba(255, 255, 255, 0.9);
  color: #0f172a;
  border-color: #ffffff;
}

.nav-ofertas.active {
  background: rgba(254, 215, 170, 0.92);
  color: #9a3412;
  border-color: rgba(255, 237, 213, 0.95);
}

.btn-sacola {
  background: rgba(16, 185, 129, 0.26);
  color: #ffffff;
  border: 1px solid rgba(110, 231, 183, 0.65);
  backdrop-filter: blur(8px);
  padding: 0.58rem 1.15rem;
  border-radius: 999px;
  cursor: pointer;
  font-weight: 700;
  transition: all 0.2s ease;
}

.btn-sacola:hover {
  background: rgba(16, 185, 129, 0.45);
  transform: translateY(-1px);
}

/* Conteúdo principal */
main {
  padding: 2rem 0 3.5rem;
  flex: 1;
}

.banner-boas-vindas {
  background: var(--glass-bg);
  backdrop-filter: blur(14px);
  -webkit-backdrop-filter: blur(14px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-lg);
  padding: 1.6rem 1.7rem;
  margin-bottom: 1.6rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  flex-wrap: wrap;
  box-shadow: var(--shadow);
}

.selo-bairro {
  display: inline-block;
  background: rgba(37, 99, 235, 0.14);
  border: 1px solid rgba(37, 99, 235, 0.28);
  color: #1e40af;
  font-size: 0.78rem;
  font-weight: 700;
  padding: 0.25rem 0.75rem;
  border-radius: 999px;
  margin-bottom: 0.55rem;
}

.banner-boas-vindas h2 {
  font-size: 1.4rem;
  letter-spacing: -0.02em;
}

.banner-boas-vindas p {
  color: var(--muted);
  font-size: 0.94rem;
  margin-top: 0.25rem;
}

.tab-section {
  display: none;
}

.tab-section.active {
  display: block;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.35rem;
  gap: 1rem;
  flex-wrap: wrap;
}

.badge-info,
.badge-oferta {
  padding: 0.35rem 0.85rem;
  border-radius: 999px;
  font-size: 0.85rem;
  font-weight: 700;
  backdrop-filter: blur(8px);
}

.badge-info {
  background: rgba(219, 234, 254, 0.82);
  color: #1e40af;
  border: 1px solid rgba(147, 197, 253, 0.7);
}

.badge-oferta {
  background: rgba(255, 237, 213, 0.86);
  color: #c2410c;
  border: 1px solid rgba(253, 186, 116, 0.75);
}

/* Grade e cards com bordas arredondadas e vidro */
.grade-produtos {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
  gap: 1.35rem;
}

.card-produto {
  background: var(--glass-bg);
  backdrop-filter: blur(14px);
  -webkit-backdrop-filter: blur(14px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-lg);
  box-shadow: var(--shadow);
  overflow: hidden;
  display: flex;
  flex-direction: column;
  transition: transform 0.22s ease, box-shadow 0.22s ease, background 0.22s ease;
}

.card-produto:hover {
  transform: translateY(-4px);
  background: var(--glass-strong);
  box-shadow: 0 20px 40px rgba(15, 23, 42, 0.16);
}

.card-img-wrap {
  position: relative;
  height: 190px;
  margin: 0.65rem 0.65rem 0;
  border-radius: var(--radius-md);
  background: rgba(226, 232, 240, 0.65);
  display: grid;
  place-items: center;
  overflow: hidden;
}

.card-img-wrap img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.sem-foto {
  color: var(--muted);
  font-weight: 600;
  font-size: 0.9rem;
}

.tag-desconto {
  position: absolute;
  top: 10px;
  left: 10px;
  background: rgba(220, 38, 38, 0.85);
  backdrop-filter: blur(6px);
  border: 1px solid rgba(254, 202, 202, 0.6);
  color: #fff;
  font-size: 0.78rem;
  font-weight: 800;
  padding: 0.25rem 0.65rem;
  border-radius: 999px;
}

.card-body {
  padding: 1rem 1.15rem 1.2rem;
  display: flex;
  flex-direction: column;
  flex: 1;
  gap: 0.5rem;
}

.card-body h3 {
  font-size: 1.08rem;
}

.card-desc {
  color: var(--muted);
  font-size: 0.9rem;
  flex: 1;
}

.estoque-txt {
  font-size: 0.82rem;
  font-weight: 600;
  color: #334155;
}

.preco-box {
  display: flex;
  align-items: baseline;
  gap: 0.5rem;
  margin: 0.25rem 0 0.35rem;
}

.preco-antigo {
  text-decoration: line-through;
  color: #64748b;
  font-size: 0.88rem;
}

.preco-atual {
  font-family: var(--font-display);
  font-size: 1.25rem;
  font-weight: 800;
  color: var(--success);
}

.estado-vazio {
  grid-column: 1 / -1;
  background: var(--glass-bg);
  backdrop-filter: blur(12px);
  border: 1.5px dashed rgba(100, 116, 139, 0.45);
  border-radius: var(--radius-lg);
  padding: 2.6rem 1.2rem;
  text-align: center;
  color: var(--muted);
}

/* Painéis e botões com transparência e bordas arredondadas */
.card-panel {
  background: var(--glass-strong);
  backdrop-filter: blur(14px);
  -webkit-backdrop-filter: blur(14px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-lg);
  box-shadow: var(--shadow);
  padding: 1.4rem;
  margin-bottom: 1.25rem;
}

.login-box {
  max-width: 420px;
  margin: 2rem auto;
}

.login-box form,
.form-grid {
  display: grid;
  gap: 0.9rem;
  margin-top: 1rem;
}

.form-grid {
  grid-template-columns: repeat(2, 1fr);
}

.full-col {
  grid-column: 1 / -1;
}

label {
  display: flex;
  flex-direction: column;
  gap: 0.35rem;
  font-size: 0.9rem;
  font-weight: 600;
}

input,
textarea,
select {
  padding: 0.65rem 0.85rem;
  border: 1px solid rgba(148, 163, 184, 0.55);
  background: rgba(255, 255, 255, 0.78);
  border-radius: var(--radius-sm);
  font-size: 0.95rem;
  font-family: var(--font-body);
}

input:focus,
textarea:focus,
select:focus {
  outline: 2px solid rgba(37, 99, 235, 0.35);
  border-color: var(--primary);
  background: #ffffff;
}

.btn-primary,
.btn-success,
.btn-secondary,
.btn-danger {
  border-radius: 999px;
  padding: 0.62rem 1.15rem;
  font-weight: 700;
  cursor: pointer;
  backdrop-filter: blur(8px);
  transition: all 0.2s ease;
}

.btn-primary {
  background: rgba(37, 99, 235, 0.2);
  color: #1d4ed8;
  border: 1px solid rgba(37, 99, 235, 0.45);
}

.btn-primary:hover {
  background: rgba(37, 99, 235, 0.34);
  transform: translateY(-1px);
}

.btn-success {
  background: rgba(5, 150, 105, 0.18);
  color: #065f46;
  border: 1px solid rgba(5, 150, 105, 0.45);
}

.btn-success:hover:not(:disabled) {
  background: rgba(5, 150, 105, 0.32);
  transform: translateY(-1px);
}

.btn-success:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.btn-secondary {
  background: rgba(255, 255, 255, 0.45);
  color: var(--text);
  border: 1px solid rgba(100, 116, 139, 0.38);
}

.btn-secondary:hover {
  background: rgba(255, 255, 255, 0.75);
}

.btn-danger {
  background: rgba(220, 38, 38, 0.16);
  color: #991b1b;
  border: 1px solid rgba(220, 38, 38, 0.42);
}

.btn-danger:hover {
  background: rgba(220, 38, 38, 0.28);
}

.btn-icon {
  background: rgba(15, 23, 42, 0.08);
  border: 1px solid rgba(15, 23, 42, 0.15);
  border-radius: 999px;
  width: 34px;
  height: 34px;
  font-size: 1rem;
  cursor: pointer;
}

.full {
  width: 100%;
}

.erro-msg {
  color: var(--danger);
  font-size: 0.88rem;
  min-height: 1.1rem;
}

.muted {
  color: var(--muted);
}

.small {
  font-size: 0.82rem;
}

/* Admin */
.admin-topbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  flex-wrap: wrap;
}

.admin-actions {
  display: flex;
  gap: 0.6rem;
  flex-wrap: wrap;
}

.admin-subtabs {
  display: flex;
  gap: 0.55rem;
  margin-bottom: 1rem;
}

.subtab-btn {
  padding: 0.55rem 1.05rem;
  border: 1px solid rgba(100, 116, 139, 0.35);
  background: rgba(255, 255, 255, 0.55);
  backdrop-filter: blur(8px);
  border-radius: 999px;
  cursor: pointer;
  font-weight: 700;
}

.subtab-btn.active {
  background: rgba(15, 23, 42, 0.82);
  color: #fff;
  border-color: rgba(15, 23, 42, 0.82);
}

.admin-subtab-content {
  display: none;
}

.admin-subtab-content.active {
  display: block;
}

.form-header,
.form-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 0.75rem;
}

.form-footer {
  justify-content: flex-end;
}

.form-oferta {
  display: flex;
  gap: 0.75rem;
  margin-top: 0.9rem;
  flex-wrap: wrap;
}

.form-oferta select {
  flex: 1;
  min-width: 200px;
}

.form-oferta input {
  width: 150px;
}

.admin-lista {
  display: grid;
  gap: 0.85rem;
}

.admin-item {
  background: var(--glass-strong);
  backdrop-filter: blur(12px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-md);
  box-shadow: var(--shadow);
  padding: 0.95rem 1.1rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  flex-wrap: wrap;
}

.admin-item-info {
  display: flex;
  align-items: center;
  gap: 0.9rem;
}

.admin-thumb {
  width: 58px;
  height: 58px;
  border-radius: var(--radius-sm);
  object-fit: cover;
  background: rgba(226, 232, 240, 0.7);
}

.admin-item-btns {
  display: flex;
  gap: 0.5rem;
}

/* Rodapé */
.footer {
  background: rgba(255, 255, 255, 0.65);
  backdrop-filter: blur(12px);
  border-top: 1px solid var(--glass-border);
  padding: 1rem 0;
  font-size: 0.85rem;
  color: var(--muted);
}

.footer-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
}

/* Sacola lateral com vidro */
aside {
  position: fixed;
  top: 0.75rem;
  right: 0.75rem;
  width: 345px;
  max-width: calc(100vw - 1.5rem);
  height: calc(100vh - 1.5rem);
  background: rgba(255, 255, 255, 0.84);
  backdrop-filter: blur(18px);
  -webkit-backdrop-filter: blur(18px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-lg);
  box-shadow: -8px 0 30px rgba(15, 23, 42, 0.18);
  padding: 1.3rem;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  transition: transform 0.24s ease;
  z-index: 30;
}

.carrinho-fechado {
  transform: translateX(calc(100% + 1.5rem));
}

.carrinho-topo {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-bottom: 1px solid rgba(148, 163, 184, 0.35);
  padding-bottom: 0.75rem;
}

#itens-carrinho {
  list-style: none;
  flex: 1;
  overflow-y: auto;
  margin: 1rem 0;
}

#itens-carrinho li {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.6rem 0;
  border-bottom: 1px solid rgba(148, 163, 184, 0.22);
  font-size: 0.92rem;
}

.total-linha {
  font-size: 1.1rem;
  margin-bottom: 0.4rem;
}

@media (max-width: 640px) {
  .form-grid {
    grid-template-columns: 1fr;
  }
}

* {
  box-sizing: border-box;
  margin: 0;
  padding: 0;
}

:root {
  --glass-bg: rgba(255, 255, 255, 0.78);
  --glass-strong: rgba(255, 255, 255, 0.92);
  --glass-border: rgba(255, 255, 255, 0.7);
  --primary: #2563eb;
  --accent: #7c3aed;
  --success: #059669;
  --oferta: #ea580c;
  --danger: #dc2626;
  --text: #0f172a;
  --muted: #475569;
  --radius-md: 20px;
  --radius-lg: 26px;
  --shadow: 0 14px 34px rgba(15, 23, 42, 0.14);
  --font-display: "Plus Jakarta Sans", "Segoe UI", sans-serif;
  --font-body: "Inter", "Segoe UI", sans-serif;
}

body {
  font-family: var(--font-body);
  color: var(--text);
  line-height: 1.55;
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background-color: #dbeafe;
}

body.pagina-principal {
  background-image:
    linear-gradient(135deg, rgba(30, 58, 138, 0.14) 0%, rgba(124, 58, 237, 0.1) 50%, rgba(249, 115, 22, 0.12) 100%),
    url("https://img.freepik.com/vetores-premium/fundo-cinza-as-melhores-fotos-de-banco-de-imagens-imagens-hd-download-de-papel-de-parede-gratis_703129-300.jpg");
  background-size: cover;
  background-position: center;
  background-attachment: fixed;
}

h1, h2, h3, .nav-btn, .btn-sacola, .btn-success {
  font-family: var(--font-display);
}

.container {
  max-width: 1100px;
  margin: 0 auto;
  padding: 0 1.2rem;
  width: 100%;
}

.header {
  background: linear-gradient(120deg, rgba(15, 23, 42, 0.88), rgba(30, 58, 138, 0.84), rgba(109, 40, 217, 0.82));
  backdrop-filter: blur(14px);
  -webkit-backdrop-filter: blur(14px);
  border-bottom: 1px solid rgba(255, 255, 255, 0.2);
  color: #fff;
  padding: 1rem 0;
  position: sticky;
  top: 0;
  z-index: 20;
  box-shadow: 0 10px 28px rgba(15, 23, 42, 0.22);
}

.header-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  flex-wrap: wrap;
}

.brand {
  display: flex;
  align-items: center;
  gap: 0.9rem;
}

.logo-box {
  position: relative;
  width: 56px;
  height: 56px;
  border-radius: 18px;
  background: linear-gradient(135deg, #fbbf24, #f97316);
  color: #0f172a;
  display: grid;
  place-items: center;
  font-weight: 800;
  font-size: 1.15rem;
  overflow: hidden;
  border: 2px solid rgba(255, 255, 255, 0.55);
  box-shadow: 0 6px 16px rgba(249, 115, 22, 0.35);
  flex-shrink: 0;
}

.logo-box img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}

.logo-fallback {
  display: none;
  font-family: var(--font-display);
  font-weight: 800;
}

.logo-box.sem-img img {
  display: none;
}

.logo-box.sem-img .logo-fallback {
  display: block;
}

.brand h1 {
  font-size: 1.28rem;
  letter-spacing: -0.02em;
  line-height: 1.2;
}

.brand .by-linha {
  font-size: 0.86rem;
  color: #fde68a;
  font-weight: 600;
  margin-top: 0.15rem;
}

.nav {
  display: flex;
  align-items: center;
  gap: 0.6rem;
  flex-wrap: wrap;
}

.nav-btn {
  background: rgba(255, 255, 255, 0.14);
  color: #ffffff;
  border: 1px solid rgba(255, 255, 255, 0.32);
  backdrop-filter: blur(8px);
  padding: 0.58rem 1.15rem;
  border-radius: 999px;
  cursor: pointer;
  font-weight: 700;
  transition: all 0.2s ease;
}

.nav-btn:hover {
  background: rgba(255, 255, 255, 0.28);
  transform: translateY(-2px);
}

.nav-btn.active {
  background: #ffffff;
  color: #1e3a8a;
  border-color: #ffffff;
  box-shadow: 0 6px 16px rgba(255, 255, 255, 0.25);
}

.nav-ofertas.active {
  background: linear-gradient(135deg, #fb923c, #ea580c);
  color: #ffffff;
  border-color: transparent;
}

.btn-sacola {
  background: rgba(16, 185, 129, 0.3);
  color: #ffffff;
  border: 1px solid rgba(110, 231, 183, 0.75);
  backdrop-filter: blur(8px);
  padding: 0.58rem 1.2rem;
  border-radius: 999px;
  cursor: pointer;
  font-weight: 700;
  transition: all 0.2s ease;
}

.btn-sacola:hover {
  background: rgba(16, 185, 129, 0.52);
  transform: translateY(-2px);
}

main {
  padding: 2rem 0 3.5rem;
  flex: 1;
}

.tab-section {
  display: none;
}

.tab-section.active {
  display: block;
}

.banner-boas-vindas {
  background: linear-gradient(125deg, rgba(255, 255, 255, 0.88), rgba(239, 246, 255, 0.84), rgba(254, 243, 199, 0.82));
  backdrop-filter: blur(14px);
  -webkit-backdrop-filter: blur(14px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-lg);
  padding: 1.8rem 2rem;
  margin-bottom: 1.8rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1.2rem;
  flex-wrap: wrap;
  box-shadow: var(--shadow);
}

.selo-bairro {
  display: inline-block;
  background: linear-gradient(135deg, #2563eb, #7c3aed);
  color: #ffffff;
  font-size: 0.78rem;
  font-weight: 700;
  padding: 0.28rem 0.8rem;
  border-radius: 999px;
  margin-bottom: 0.65rem;
}

.banner-boas-vindas h2 {
  font-size: 1.5rem;
  letter-spacing: -0.02em;
  color: #0f172a;
}

.banner-boas-vindas p {
  color: var(--muted);
  font-size: 0.96rem;
  margin-top: 0.3rem;
}

.section-header {
  background: var(--glass-bg);
  backdrop-filter: blur(12px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-md);
  padding: 1.2rem 1.5rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1.4rem;
  gap: 1rem;
  flex-wrap: wrap;
  box-shadow: var(--shadow);
}

.badge-info,
.badge-oferta {
  padding: 0.4rem 0.95rem;
  border-radius: 999px;
  font-size: 0.86rem;
  font-weight: 700;
}

.badge-info {
  background: rgba(37, 99, 235, 0.14);
  color: #1d4ed8;
  border: 1px solid rgba(37, 99, 235, 0.3);
}

.badge-oferta {
  background: rgba(234, 88, 12, 0.14);
  color: #c2410c;
  border: 1px solid rgba(234, 88, 12, 0.35);
}

.grade-produtos {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(255px, 1fr));
  gap: 1.4rem;
}

.card-produto {
  background: var(--glass-bg);
  backdrop-filter: blur(14px);
  -webkit-backdrop-filter: blur(14px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-lg);
  box-shadow: var(--shadow);
  overflow: hidden;
  display: flex;
  flex-direction: column;
  transition: transform 0.22s ease, box-shadow 0.22s ease;
}

.card-produto:hover {
  transform: translateY(-5px);
  background: var(--glass-strong);
  box-shadow: 0 22px 42px rgba(15, 23, 42, 0.18);
}

.card-img-wrap {
  position: relative;
  height: 195px;
  margin: 0.7rem 0.7rem 0;
  border-radius: var(--radius-md);
  background: linear-gradient(135deg, #e0e7ff, #f3e8ff);
  display: grid;
  place-items: center;
  overflow: hidden;
}

.card-img-wrap img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.sem-foto {
  color: #4338ca;
  font-weight: 600;
  font-size: 0.9rem;
}

.tag-desconto {
  position: absolute;
  top: 10px;
  left: 10px;
  background: linear-gradient(135deg, #f97316, #dc2626);
  color: #fff;
  font-size: 0.8rem;
  font-weight: 800;
  padding: 0.26rem 0.7rem;
  border-radius: 999px;
  box-shadow: 0 4px 12px rgba(220, 38, 38, 0.35);
}

.card-body {
  padding: 1.05rem 1.2rem 1.25rem;
  display: flex;
  flex-direction: column;
  flex: 1;
  gap: 0.5rem;
}

.card-body h3 {
  font-size: 1.1rem;
}

.card-desc {
  color: var(--muted);
  font-size: 0.9rem;
  flex: 1;
}

.estoque-txt {
  font-size: 0.82rem;
  font-weight: 600;
  color: #334155;
}

.preco-box {
  display: flex;
  align-items: baseline;
  gap: 0.5rem;
  margin: 0.2rem 0 0.4rem;
}

.preco-antigo {
  text-decoration: line-through;
  color: #64748b;
  font-size: 0.88rem;
}

.preco-atual {
  font-family: var(--font-display);
  font-size: 1.3rem;
  font-weight: 800;
  color: var(--success);
}

.btn-success {
  width: 100%;
  background: rgba(5, 150, 105, 0.16);
  color: #065f46;
  border: 1px solid rgba(5, 150, 105, 0.45);
  border-radius: 999px;
  padding: 0.65rem 1rem;
  font-weight: 700;
  cursor: pointer;
  transition: all 0.2s ease;
}

.btn-success:hover:not(:disabled) {
  background: rgba(5, 150, 105, 0.3);
  transform: translateY(-1px);
}

.btn-success:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.estado-vazio {
  grid-column: 1 / -1;
  background: var(--glass-bg);
  backdrop-filter: blur(12px);
  border: 2px dashed rgba(37, 99, 235, 0.35);
  border-radius: var(--radius-lg);
  padding: 3rem 1.2rem;
  text-align: center;
  color: #334155;
  font-weight: 600;
  font-size: 1rem;
}

aside {
  position: fixed;
  top: 0.85rem;
  right: 0.85rem;
  width: 350px;
  max-width: calc(100vw - 1.7rem);
  height: calc(100vh - 1.7rem);
  background: rgba(255, 255, 255, 0.88);
  backdrop-filter: blur(18px);
  -webkit-backdrop-filter: blur(18px);
  border: 1px solid var(--glass-border);
  border-radius: var(--radius-lg);
  box-shadow: -10px 0 34px rgba(15, 23, 42, 0.2);
  padding: 1.4rem;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  transition: transform 0.25s ease;
  z-index: 40;
}

.carrinho-fechado {
  transform: translateX(calc(100% + 2rem));
}

.carrinho-topo {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-bottom: 1px solid rgba(148, 163, 184, 0.35);
  padding-bottom: 0.8rem;
}

.btn-icon {
  background: rgba(15, 23, 42, 0.08);
  border: none;
  border-radius: 999px;
  width: 34px;
  height: 34px;
  font-size: 1rem;
  cursor: pointer;
}

#itens-carrinho {
  list-style: none;
  flex: 1;
  overflow-y: auto;
  margin: 1rem 0;
}

#itens-carrinho li {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.6rem 0;
  border-bottom: 1px solid rgba(148, 163, 184, 0.22);
  font-size: 0.94rem;
}

.total-linha {
  font-size: 1.15rem;
  margin-bottom: 0.45rem;
}

.muted {
  color: var(--muted);
}

.small {
  font-size: 0.82rem;
  margin-bottom: 0.8rem;
}

.btn-secondary {
  width: 100%;
  background: rgba(15, 23, 42, 0.08);
  color: var(--text);
  border: 1px solid rgba(15, 23, 42, 0.2);
  border-radius: 999px;
  padding: 0.62rem 1rem;
  font-weight: 700;
  cursor: pointer;
}

.btn-secondary:hover {
  background: rgba(15, 23, 42, 0.14);
}

.footer {
  background: rgba(255, 255, 255, 0.72);
  backdrop-filter: blur(12px);
  border-top: 1px solid var(--glass-border);
  padding: 1.1rem 0;
  font-size: 0.86rem;
  color: var(--muted);
  text-align: center;
}

/* =============================
   AJUSTES PARA CELULAR (MOBILE)
   ============================= */
@media (max-width: 640px) {
  body.pagina-principal {
    background-attachment: scroll;
  }

  .container {
    padding: 0 0.95rem;
  }

  .header {
    padding: 0.85rem 0;
  }

  .logo-box {
    width: 44px;
    height: 44px;
    border-radius: 14px;
  }

  .brand h1 {
    font-size: 1.05rem;
  }

  .brand .by-linha {
    font-size: 0.78rem;
  }

  .nav {
    width: 100%;
    justify-content: space-between;
    gap: 0.4rem;
  }

  .nav-btn,
  .btn-sacola {
    padding: 0.48rem 0.85rem;
    font-size: 0.84rem;
  }

  main {
    padding: 1.25rem 0 2.5rem;
  }

  .banner-boas-vindas,
  .section-header {
    padding: 1.15rem 1.2rem;
    border-radius: 20px;
  }

  .banner-boas-vindas h2 {
    font-size: 1.2rem;
  }

  .grade-produtos {
    grid-template-columns: 1fr;
    gap: 1rem;
  }

  .card-img-wrap {
    height: 175px;
  }

  aside {
    top: 0.5rem;
    right: 0.5rem;
    width: calc(100vw - 1rem);
    max-width: calc(100vw - 1rem);
    height: calc(100vh - 1rem);
    padding: 1.1rem;
  }
}