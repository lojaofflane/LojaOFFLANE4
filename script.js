const CHAVE_PRODUTOS = "offlane_produtos_v1";
const CHAVE_PEDIDOS = "offlane_pedidos_v1";
const CHAVE_PIX = "d3cc2c8e-2d80-4b41-92e8-d310f4edd101";
const PAGINA = document.body.dataset.pagina || "loja";

let produtos = lerProdutosSalvos();
let sacola = [];
let selecaoAtualCompra = null; // { modo: "item" | "tudo", itens: [...], total: number }

function lerProdutosSalvos() {
  try {
    const raw = localStorage.getItem(CHAVE_PRODUTOS);
    const parsed = raw ? JSON.parse(raw) : [];
    return Array.isArray(parsed) ? parsed : [];
  } catch {
    return [];
  }
}

function lerPedidosSalvos() {
  try {
    const raw = localStorage.getItem(CHAVE_PEDIDOS);
    const parsed = raw ? JSON.parse(raw) : [];
    return Array.isArray(parsed) ? parsed : [];
  } catch {
    return [];
  }
}

function salvarPedidos(lista) {
  localStorage.setItem(CHAVE_PEDIDOS, JSON.stringify(lista));
}

function formatarReal(valor) {
  return Number(valor || 0).toLocaleString("pt-BR", {
    style: "currency",
    currency: "BRL",
  });
}

function calcularPrecoFinal(preco, desconto) {
  const p = Number(preco) || 0;
  const d = Number(desconto) || 0;
  if (d > 0 && d < 100) {
    return Number((p * (1 - d / 100)).toFixed(2));
  }
  return p;
}

function abrirAba(nomeAba) {
  document.querySelectorAll(".nav-btn[data-tab]").forEach((b) => {
    b.classList.toggle("active", b.dataset.tab === nomeAba);
  });

  document.querySelectorAll(".tab-section").forEach((sec) => {
    sec.classList.toggle("active", sec.id === `tab-${nomeAba}`);
  });
}

function agruparSacola() {
  const agrupados = new Map();
  sacola.forEach((item) => {
    const atual = agrupados.get(item.id) || { ...item, qtd: 0 };
    atual.qtd += 1;
    agrupados.set(item.id, atual);
  });
  return Array.from(agrupados.values());
}

function criarCardProduto(p) {
  const temDesconto = Number(p.desconto) > 0;
  const precoFinal = calcularPrecoFinal(p.preco, p.desconto);
  const estoqueMax = Math.max(0, Number(p.estoque) || 0);
  const qtdNaSacola = sacola.filter((item) => item.id === p.id).length;
  const semEstoque = estoqueMax <= 0;
  const atingiuLimite = qtdNaSacola >= estoqueMax;

  let textoBotao = "Adicionar à sacola";
  if (semEstoque) {
    textoBotao = "Esgotado";
  } else if (atingiuLimite) {
    textoBotao = "Limite do estoque na sacola";
  }

  return `
    <article class="card-produto">
      <div class="card-img-wrap">
        ${temDesconto ? `<span class="tag-desconto">-${p.desconto}%</span>` : ""}
        ${
          p.imagem
            ? `<img src="${p.imagem}" alt="${p.nome}" />`
            : `<span class="sem-foto">Sem imagem</span>`
        }
      </div>
      <div class="card-body">
        <h3>${p.nome || "Produto"}</h3>
        <p class="card-desc">${p.descricao || ""}</p>
        <p class="estoque-txt">Estoque: ${semEstoque ? "Esgotado" : `${estoqueMax} un.`}</p>
        <div class="preco-box">
          ${temDesconto ? `<span class="preco-antigo">${formatarReal(p.preco)}</span>` : ""}
          <span class="preco-atual">${formatarReal(precoFinal)}</span>
        </div>
        <button
          type="button"
          class="btn-success"
          ${semEstoque || atingiuLimite ? "disabled" : ""}
          onclick="adicionarSacola(${p.id})"
        >
          ${textoBotao}
        </button>
      </div>
    </article>
  `;
}

function renderizarLoja() {
  produtos = lerProdutosSalvos();

  const listaProdutos = document.getElementById("lista-produtos");
  const listaOfertas = document.getElementById("lista-ofertas");
  const contadorLoja = document.getElementById("contador-loja");
  const contadorOfertas = document.getElementById("contador-ofertas");

  if (!listaProdutos || !listaOfertas) return;

  const disponiveis = produtos.filter((p) => Number(p.estoque) > 0);
  const emOferta = disponiveis.filter((p) => Number(p.desconto) > 0);

  if (contadorLoja) {
    contadorLoja.textContent = `${disponiveis.length} ${disponiveis.length === 1 ? "item" : "itens"}`;
  }
  if (contadorOfertas) {
    contadorOfertas.textContent = `${emOferta.length} em oferta`;
  }

  listaProdutos.innerHTML = disponiveis.length
    ? disponiveis.map(criarCardProduto).join("")
    : `<div class="estado-vazio">Nenhum produto disponível no momento.</div>`;

  listaOfertas.innerHTML = emOferta.length
    ? emOferta.map(criarCardProduto).join("")
    : `<div class="estado-vazio">Nenhuma oferta ativa no momento.</div>`;
}

function atualizarSacola() {
  const itensEl = document.getElementById("itens-carrinho");
  const qtdEl = document.getElementById("qtd-itens");
  const totalEl = document.getElementById("total-carrinho");
  const btnComprarTudo = document.getElementById("btn-comprar-tudo");

  if (!itensEl || !qtdEl || !totalEl) return;

  qtdEl.textContent = sacola.length;

  const total = sacola.reduce((soma, item) => soma + Number(item.preco || 0), 0);
  totalEl.textContent = formatarReal(total);

  if (btnComprarTudo) {
    btnComprarTudo.disabled = sacola.length === 0;
  }

  if (!sacola.length) {
    itensEl.innerHTML = `<li class="muted">Sua sacola está vazia.</li>`;
    return;
  }

  const agrupados = agruparSacola();

  itensEl.innerHTML = agrupados
    .map(
      (item) => `
        <li class="item-sacola-card">
          <div class="item-sacola-topo">
            <span><strong>${item.qtd}x</strong> ${item.nome}</span>
            <strong>${formatarReal(item.preco * item.qtd)}</strong>
          </div>
          <div class="item-sacola-acoes">
            <button type="button" class="btn-mini" onclick="iniciarCompraItem(${item.id})">
              Comprar este item (${formatarReal(item.preco * item.qtd)})
            </button>
            <button type="button" class="btn-mini-remover" onclick="removerItemSacola(${item.id})">
              Remover 1
            </button>
          </div>
        </li>
      `
    )
    .join("");
}

function preencherResumoCheckout() {
  const resumoEl = document.getElementById("resumo-checkout");
  if (!resumoEl || !selecaoAtualCompra) return;

  const linhas = selecaoAtualCompra.itens
    .map((i) => `<p><strong>${i.qtd}x</strong> ${i.nome} — ${formatarReal(i.preco * i.qtd)}</p>`)
    .join("");

  resumoEl.innerHTML = `
    <p class="small muted" style="margin-bottom: 0.4rem;">
      ${selecaoAtualCompra.modo === "item" ? "Compra de item selecionado" : "Compra da sacola inteira"}
    </p>
    ${linhas}
    <p class="total-linha" style="margin-top: 0.65rem; margin-bottom: 0;">
      Valor do Pix: <strong>${formatarReal(selecaoAtualCompra.total)}</strong>
    </p>
  `;
}

function preencherResumoPix(dadosPedido) {
  const resumoPixEl = document.getElementById("resumo-pix");
  if (!resumoPixEl || !dadosPedido) return;

  const itensStr = dadosPedido.itens.map((i) => `${i.qtd}x ${i.nome}`).join(", ");
  resumoPixEl.innerHTML = `
    <p><strong>Cliente:</strong> ${dadosPedido.nome}</p>
    <p><strong>CPF:</strong> ${dadosPedido.cpf}</p>
    <p><strong>Telefone:</strong> ${dadosPedido.telefone}</p>
    <p><strong>Residência:</strong> ${dadosPedido.residencia}</p>
    <p><strong>Itens:</strong> ${itensStr}</p>
    <p class="total-linha" style="margin-top: 0.55rem; margin-bottom: 0;">
      Valor a transferir no Pix: <strong>${formatarReal(dadosPedido.total)}</strong>
    </p>
  `;
}

function registrarPedidoNoAdmin(pedido) {
  const pedidos = lerPedidosSalvos();
  pedidos.unshift(pedido);
  salvarPedidos(pedidos);
}

/* Funções usadas também na aba de Pedidos do painel admin */
function concluirEntrega(idPedido) {
  const atualizados = lerPedidosSalvos().filter((p) => Number(p.id) !== Number(idPedido));
  salvarPedidos(atualizados);
  renderizarPedidos();
}

function renderizarPedidos() {
  const container = document.getElementById("lista-pedidos-admin");
  const contador = document.getElementById("contador-pedidos");
  if (!container) return;

  const pedidos = lerPedidosSalvos();

  if (contador) {
    contador.textContent = `${pedidos.length} ${pedidos.length === 1 ? "pedido" : "pedidos"}`;
  }

  if (!pedidos.length) {
    container.innerHTML = `<div class="estado-vazio">Nenhum pedido pendente no momento.</div>`;
    return;
  }

  container.innerHTML = pedidos
    .map((pedido) => {
      const itensTexto =
        Array.isArray(pedido.itens) && pedido.itens.length
          ? pedido.itens.map((i) => `${i.qtd || 1}x ${i.nome}`).join(", ")
          : "Itens da sacola";

      return `
        <article class="card-pedido-admin">
          <div class="pedido-topo">
            <div>
              <h3>${pedido.nome || "Cliente"}</h3>
              <span class="muted small">${pedido.criadoEm || ""}</span>
            </div>
            <strong class="preco-atual">${formatarReal(pedido.total)}</strong>
          </div>

          <div class="pedido-dados">
            <p><strong>Nome:</strong> ${pedido.nome || "-"}</p>
            <p><strong>CPF:</strong> ${pedido.cpf || "-"}</p>
            <p><strong>Telefone:</strong> ${pedido.telefone || "-"}</p>
            <p><strong>Local:</strong> ${pedido.residencia || "-"}</p>
            <p><strong>Itens:</strong> ${itensTexto}</p>
          </div>

          <button
            type="button"
            class="btn-concluir-entrega"
            onclick="concluirEntrega(${pedido.id})"
          >
            Concluir entrega
          </button>
        </article>
      `;
    })
    .join("");
}

if (PAGINA === "loja") {
  const painel = document.getElementById("painel-carrinho");
  const btnCarrinho = document.getElementById("btn-carrinho");
  const btnFechar = document.getElementById("fechar-carrinho");
  const btnLimpar = document.getElementById("btn-limpar");
  const btnComprarTudo = document.getElementById("btn-comprar-tudo");
  const formCheckout = document.getElementById("form-checkout");
  const erroCheckout = document.getElementById("erro-checkout");
  const btnVoltarCheckout = document.getElementById("btn-voltar-loja-checkout");
  const btnVoltarPix = document.getElementById("btn-voltar-inicio-pix");
  const btnCopiarPix = document.getElementById("btn-copiar-pix");
  const statusCopiarPix = document.getElementById("status-copiar-pix");

  if (btnCarrinho && painel) {
    btnCarrinho.addEventListener("click", () => {
      painel.classList.remove("carrinho-fechado");
    });
  }

  if (btnFechar && painel) {
    btnFechar.addEventListener("click", () => {
      painel.classList.add("carrinho-fechado");
    });
  }

  if (btnLimpar) {
    btnLimpar.addEventListener("click", () => {
      sacola = [];
      atualizarSacola();
      renderizarLoja();
    });
  }

  if (btnComprarTudo) {
    btnComprarTudo.addEventListener("click", () => {
      if (!sacola.length) return;
      const itensAgrupados = agruparSacola();
      const total = sacola.reduce((soma, item) => soma + Number(item.preco || 0), 0);

      selecaoAtualCompra = {
        modo: "tudo",
        itens: itensAgrupados,
        total,
      };

      if (erroCheckout) erroCheckout.textContent = "";
      preencherResumoCheckout();
      if (painel) painel.classList.add("carrinho-fechado");
      abrirAba("checkout");
    });
  }

  if (formCheckout) {
    formCheckout.addEventListener("submit", (event) => {
      event.preventDefault();

      const nome = document.getElementById("cliente-nome")?.value.trim() || "";
      const cpf = document.getElementById("cliente-cpf")?.value.trim() || "";
      const residencia = document.getElementById("cliente-residencia")?.value.trim() || "";
      const telefone = document.getElementById("cliente-telefone")?.value.trim() || "";

      if (!selecaoAtualCompra || !selecaoAtualCompra.itens.length) {
        if (erroCheckout) erroCheckout.textContent = "Selecione um item ou a sacola antes de comprar.";
        return;
      }

      if (!nome || !cpf || !residencia || !telefone) {
        if (erroCheckout) {
          erroCheckout.textContent = "Preencha Nome, CPF, Residência e Número de telefone.";
        }
        return;
      }

      if (erroCheckout) erroCheckout.textContent = "";

      const pedidoFinal = {
        id: Date.now(),
        nome,
        cpf,
        residencia,
        telefone,
        itens: selecaoAtualCompra.itens,
        total: selecaoAtualCompra.total,
        criadoEm: new Date().toLocaleString("pt-BR"),
      };

      registrarPedidoNoAdmin(pedidoFinal);

      if (selecaoAtualCompra.modo === "tudo") {
        sacola = [];
      } else {
        selecaoAtualCompra.itens.forEach((comprado) => {
          let restamRemover = comprado.qtd;
          sacola = sacola.filter((item) => {
            if (Number(item.id) === Number(comprado.id) && restamRemover > 0) {
              restamRemover -= 1;
              return false;
            }
            return true;
          });
        });
      }

      atualizarSacola();
      renderizarLoja();
      preencherResumoPix(pedidoFinal);
      if (statusCopiarPix) statusCopiarPix.textContent = "";
      formCheckout.reset();
      abrirAba("pix");
    });
  }

  if (btnVoltarCheckout) {
    btnVoltarCheckout.addEventListener("click", () => {
      abrirAba("loja");
    });
  }

  if (btnVoltarPix) {
    btnVoltarPix.addEventListener("click", () => {
      abrirAba("loja");
    });
  }

  if (btnCopiarPix) {
    btnCopiarPix.addEventListener("click", async () => {
      try {
        if (navigator.clipboard && navigator.clipboard.writeText) {
          await navigator.clipboard.writeText(CHAVE_PIX);
        } else {
          const temp = document.createElement("textarea");
          temp.value = CHAVE_PIX;
          document.body.appendChild(temp);
          temp.select();
          document.execCommand("copy");
          document.body.removeChild(temp);
        }
        if (statusCopiarPix) {
          statusCopiarPix.textContent = "Chave Pix copiada!";
        }
      } catch {
        if (statusCopiarPix) {
          statusCopiarPix.textContent = `Copie manualmente: ${CHAVE_PIX}`;
        }
      }
    });
  }

  document.querySelectorAll(".nav-btn[data-tab]").forEach((btn) => {
    btn.addEventListener("click", () => {
      abrirAba(btn.dataset.tab);
    });
  });

  window.adicionarSacola = function (id) {
    produtos = lerProdutosSalvos();
    const prod = produtos.find((p) => Number(p.id) === Number(id));
    if (!prod) return;

    const estoqueMax = Math.max(0, Number(prod.estoque) || 0);
    const qtdAtual = sacola.filter((item) => Number(item.id) === Number(id)).length;

    if (estoqueMax <= 0 || qtdAtual >= estoqueMax) {
      renderizarLoja();
      return;
    }

    sacola.push({
      id: Number(prod.id),
      nome: prod.nome,
      preco: calcularPrecoFinal(prod.preco, prod.desconto),
    });

    atualizarSacola();
    renderizarLoja();
  };

  window.removerItemSacola = function (id) {
    const idx = sacola.findIndex((item) => Number(item.id) === Number(id));
    if (idx !== -1) {
      sacola.splice(idx, 1);
      atualizarSacola();
      renderizarLoja();
    }
  };

  window.iniciarCompraItem = function (id) {
    const itensDoId = sacola.filter((item) => Number(item.id) === Number(id));
    if (!itensDoId.length) return;

    const totalItem = itensDoId.reduce((soma, item) => soma + Number(item.preco || 0), 0);
    selecaoAtualCompra = {
      modo: "item",
      itens: [
        {
          id: Number(id),
          nome: itensDoId[0].nome,
          preco: itensDoId[0].preco,
          qtd: itensDoId.length,
        },
      ],
      total: totalItem,
    };

    if (erroCheckout) erroCheckout.textContent = "";
    preencherResumoCheckout();
    if (painel) painel.classList.add("carrinho-fechado");
    abrirAba("checkout");
  };

  renderizarLoja();
  atualizarSacola();
}