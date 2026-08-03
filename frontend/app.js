const els = {
  authView: document.querySelector("#auth-view"),
  appView: document.querySelector("#app-view"),
  content: document.querySelector("#content"),
  pageTitle: document.querySelector("#page-title"),
  roleLabel: document.querySelector("#role-label"),
  sideNav: document.querySelector("#side-nav"),
  bottomNav: document.querySelector("#bottom-nav"),
  toast: document.querySelector("#toast"),
  apiBaseInput: document.querySelector("#api-base-input")
};

const state = {
  token: localStorage.getItem("trufas.token"),
  apiBase: localStorage.getItem("trufas.apiBase") || "http://localhost:5108",
  preview: false,
  user: null,
  route: "catalogo",
  quantities: {},
  manualDraft: {
    clienteId: "",
    dataFinalizacao: "",
    observacao: ""
  },
  manualItems: [{ trufaId: "", quantidade: 1 }],
  filters: {
    pedidosStatus: "",
    pedidosPagamento: ""
  }
};

const demoTrufas = [
  {
    id: 1,
    sabor: "Brigadeiro",
    descricao: "Classica, cremosa e coberta com granulado.",
    preco: 3.5,
    quantidadeEstoque: 28,
    ativa: true,
    disponivel: true,
    imagemUrl: "assets/mascot.png"
  },
  {
    id: 2,
    sabor: "Morango",
    descricao: "Recheio de morango com chocolate macio.",
    preco: 3.8,
    quantidadeEstoque: 21,
    ativa: true,
    disponivel: true,
    imagemUrl: "assets/mascot.png"
  },
  {
    id: 3,
    sabor: "Ninho com Nutella",
    descricao: "Leite Ninho com creme de avela.",
    preco: 4.5,
    quantidadeEstoque: 5,
    ativa: true,
    disponivel: true,
    imagemUrl: "assets/mascot.png"
  },
  {
    id: 4,
    sabor: "Maracuja",
    descricao: "Recheio azedinho e chocolate ao leite.",
    preco: 4,
    quantidadeEstoque: 0,
    ativa: true,
    disponivel: false,
    imagemUrl: "assets/mascot.png"
  }
];

const demo = {
  nextOrderId: 104,
  trufas: demoTrufas,
  clientes: [
    {
      id: "cliente-1",
      nome: "Juliana Souza",
      email: "juliana@email.com",
      perfis: ["Cliente"]
    },
    {
      id: "cliente-2",
      nome: "Maria Alves",
      email: "maria@email.com",
      perfis: ["Cliente"]
    },
    {
      id: "cliente-3",
      nome: "Carla Pereira",
      email: "carla@email.com",
      perfis: ["Cliente"]
    }
  ],
  cart: null,
  pedidos: [
    {
      id: 101,
      clienteId: "cliente-1",
      nomeCliente: "Juliana Souza",
      emailCliente: "juliana@email.com",
      dataCriacao: new Date(Date.now() - 1000 * 60 * 60 * 7).toISOString(),
      dataFinalizacao: null,
      dataPagamento: null,
      criadoPeloAdmin: false,
      observacao: null,
      status: "Pendente",
      statusPagamento: "Pendente",
      valorTotal: 11.8,
      itens: [
        itemResponse(1, 2),
        itemResponse(2, 1)
      ]
    },
    {
      id: 102,
      clienteId: "cliente-2",
      nomeCliente: "Maria Alves",
      emailCliente: "maria@email.com",
      dataCriacao: new Date(Date.now() - 1000 * 60 * 60 * 30).toISOString(),
      dataFinalizacao: new Date(Date.now() - 1000 * 60 * 60 * 28).toISOString(),
      dataPagamento: null,
      criadoPeloAdmin: true,
      observacao: "Pedido presencial no intervalo.",
      status: "Finalizado",
      statusPagamento: "Pendente",
      valorTotal: 15.3,
      itens: [
        itemResponse(3, 2),
        itemResponse(2, 1)
      ]
    },
    {
      id: 103,
      clienteId: "cliente-1",
      nomeCliente: "Juliana Souza",
      emailCliente: "juliana@email.com",
      dataCriacao: new Date(Date.now() - 1000 * 60 * 60 * 70).toISOString(),
      dataFinalizacao: new Date(Date.now() - 1000 * 60 * 60 * 68).toISOString(),
      dataPagamento: new Date(Date.now() - 1000 * 60 * 60 * 40).toISOString(),
      criadoPeloAdmin: false,
      observacao: null,
      status: "Finalizado",
      statusPagamento: "Pago",
      valorTotal: 10.5,
      itens: [
        itemResponse(1, 3)
      ]
    }
  ]
};

function itemResponse(trufaId, quantidade) {
  const trufa = demoTrufas.find(item => item.id === trufaId) || {
    id: trufaId,
    sabor: "Trufa",
    preco: 0
  };

  return {
    trufaId,
    sabor: trufa.sabor,
    quantidade,
    precoUnitario: trufa.preco,
    subtotal: quantidade * trufa.preco
  };
}

const clientRoutes = [
  { id: "catalogo", label: "Cardapio", icon: "▦" },
  { id: "carrinho", label: "Carrinho", icon: "+" },
  { id: "pedidos", label: "Pedidos", icon: "◷" },
  { id: "pagamentos", label: "Pagamentos", icon: "$" },
  { id: "perfil", label: "Perfil", icon: "◎" }
];

const adminRoutes = [
  { id: "dashboard", label: "Dashboard", icon: "▥" },
  { id: "admin-pedidos", label: "Pedidos", icon: "◷" },
  { id: "fiado", label: "Fiado", icon: "$" },
  { id: "estoque", label: "Estoque", icon: "▣" },
  { id: "clientes", label: "Clientes", icon: "◎" },
  { id: "relatorios", label: "Relatorios", icon: "▤" }
];

const navPresentation = {
  catalogo: { label: "Cardapio", icon: "C" },
  carrinho: { label: "Carrinho", icon: "+" },
  pedidos: { label: "Pedidos", icon: "P" },
  pagamentos: { label: "Pagamentos", icon: "$" },
  perfil: { label: "Perfil", icon: "U" },
  dashboard: { label: "Painel", icon: "D" },
  "admin-pedidos": { label: "Pedidos", icon: "P" },
  fiado: { label: "Fiado", icon: "$" },
  estoque: { label: "Estoque", icon: "E" },
  clientes: { label: "Clientes", icon: "U" },
  relatorios: { label: "Relatorios", icon: "R" }
};

function isAdmin() {
  return state.user?.perfis?.includes("Administrador");
}

function formatMoney(value) {
  return Number(value || 0).toLocaleString("pt-BR", {
    style: "currency",
    currency: "BRL"
  });
}

function formatDateTime(value) {
  if (!value) return "-";

  return new Date(value).toLocaleString("pt-BR", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit"
  });
}

function escapeHtml(value) {
  return String(value ?? "")
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#039;");
}

function statusPill(status) {
  const danger = status === "Cancelado";
  const success = status === "Finalizado" || status === "Pago";
  const warning = status === "Pendente" || status === "EmPreparacao";
  const cls = success ? "success" : danger ? "danger" : warning ? "warning" : "";
  return `<span class="pill ${cls}">${escapeHtml(status)}</span>`;
}

function showToast(message) {
  els.toast.textContent = message;
  els.toast.classList.add("show");
  setTimeout(() => els.toast.classList.remove("show"), 2600);
}

async function api(path, options = {}) {
  if (state.preview) {
    return demoApi(path, options);
  }

  const headers = new Headers(options.headers || {});

  if (!(options.body instanceof FormData)) {
    headers.set("Content-Type", "application/json");
  }

  if (state.token) {
    headers.set("Authorization", `Bearer ${state.token}`);
  }

  const response = await fetch(`${state.apiBase}${path}`, {
    ...options,
    headers
  });

  if (response.status === 204) return null;

  const text = await response.text();
  let data = null;

  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = { mensagem: text };
    }
  }

  if (!response.ok) {
    throw new Error(
      data?.mensagem ||
      data?.title ||
      data?.errors?.[0] ||
      `Erro ${response.status}`
    );
  }

  return data;
}

async function demoApi(path, options = {}) {
  const method = (options.method || "GET").toUpperCase();
  const url = new URL(path, "http://demo.local");
  const body = options.body ? JSON.parse(options.body) : null;

  await new Promise(resolve => setTimeout(resolve, 120));

  if (url.pathname === "/api/auth/me") {
    return state.user;
  }

  if (url.pathname === "/api/auth/clientes") {
    return demo.clientes;
  }

  if (url.pathname === "/api/trufas" && method === "GET") {
    const incluirInativas = url.searchParams.get("incluirInativas") === "true";
    const disponivel = url.searchParams.get("disponivel");

    return demo.trufas.filter(trufa => {
      if (!incluirInativas && !trufa.ativa) return false;
      if (disponivel === "true") return trufa.ativa && trufa.quantidadeEstoque > 0;
      if (disponivel === "false") return trufa.ativa && trufa.quantidadeEstoque === 0;
      return true;
    });
  }

  if (url.pathname === "/api/trufas" && method === "POST") {
    const trufa = {
      id: Math.max(...demo.trufas.map(item => item.id)) + 1,
      sabor: body.sabor,
      descricao: body.descricao,
      preco: body.preco,
      quantidadeEstoque: body.quantidadeEstoque,
      ativa: body.ativa,
      disponivel: body.ativa && body.quantidadeEstoque > 0,
      imagemUrl: body.imagemUrl || "assets/mascot.png"
    };

    demo.trufas.push(trufa);
    return trufa;
  }

  const trufaMatch = url.pathname.match(/^\/api\/trufas\/(\d+)(?:\/estoque)?$/);
  if (trufaMatch && (method === "PUT" || method === "PATCH")) {
    const trufa = demo.trufas.find(item => item.id === Number(trufaMatch[1]));
    if (!trufa) throw new Error("Trufa nao encontrada.");

    if (url.pathname.endsWith("/estoque")) {
      trufa.quantidadeEstoque = body.quantidadeEstoque;
    } else {
      Object.assign(trufa, {
        sabor: body.sabor,
        descricao: body.descricao,
        preco: body.preco,
        quantidadeEstoque: body.quantidadeEstoque,
        ativa: body.ativa,
        imagemUrl: body.imagemUrl || trufa.imagemUrl
      });
    }

    trufa.disponivel = trufa.ativa && trufa.quantidadeEstoque > 0;
    return trufa;
  }

  if (url.pathname === "/api/pedidos/carrinho" && method === "GET") {
    if (!demo.cart) throw new Error("O carrinho esta vazio.");
    return demo.cart;
  }

  if (url.pathname === "/api/pedidos/carrinho/itens" && method === "POST") {
    const item = itemResponse(body.trufaId, body.quantidade);

    if (!demo.cart) {
      demo.cart = createDemoOrder("cliente-1", "Juliana Souza", "juliana@email.com", "Carrinho", []);
    }

    const existing = demo.cart.itens.find(cartItem => cartItem.trufaId === body.trufaId);
    if (existing) {
      existing.quantidade += body.quantidade;
      existing.subtotal = existing.quantidade * existing.precoUnitario;
    } else {
      demo.cart.itens.push(item);
    }

    recalcOrder(demo.cart);
    return demo.cart;
  }

  const cartItemMatch = url.pathname.match(/^\/api\/pedidos\/carrinho\/itens\/(\d+)$/);
  if (cartItemMatch && demo.cart) {
    const trufaId = Number(cartItemMatch[1]);

    if (method === "DELETE") {
      demo.cart.itens = demo.cart.itens.filter(item => item.trufaId !== trufaId);
    }

    if (method === "PUT") {
      const item = demo.cart.itens.find(cartItem => cartItem.trufaId === trufaId);
      if (item) {
        item.quantidade = body.quantidade;
        item.subtotal = item.quantidade * item.precoUnitario;
      }
    }

    recalcOrder(demo.cart);
    if (!demo.cart.itens.length) demo.cart = null;
    return null;
  }

  if (url.pathname === "/api/pedidos/carrinho/finalizar" && method === "POST") {
    if (!demo.cart) throw new Error("Carrinho nao encontrado.");
    demo.cart.status = "Pendente";
    demo.cart.statusPagamento = "Pendente";
    demo.cart.dataCriacao = new Date().toISOString();
    demo.pedidos.unshift(demo.cart);
    const response = demo.cart;
    demo.cart = null;
    return response;
  }

  if (url.pathname === "/api/pedidos/meus") {
    const status = url.searchParams.get("status");
    const pagamento = url.searchParams.get("pagamento");
    const pedidos = demo.pedidos.filter(pedido => {
      if (pedido.clienteId !== "cliente-1") return false;
      if (status && pedido.status !== status) return false;
      if (pagamento && pedido.statusPagamento !== pagamento) return false;
      return true;
    });

    return paged(pedidos);
  }

  if (url.pathname === "/api/pedidos/minha-divida") {
    const pedidosPendentes = demo.pedidos.filter(pedido =>
      pedido.clienteId === "cliente-1" &&
      pedido.status === "Finalizado" &&
      pedido.statusPagamento === "Pendente"
    );

    return {
      totalPendente: pedidosPendentes.reduce((total, pedido) => total + pedido.valorTotal, 0),
      quantidadePedidosPendentes: pedidosPendentes.length,
      pedidosPendentes
    };
  }

  if (url.pathname === "/api/pedidos" && method === "GET") {
    const status = url.searchParams.get("status");
    const pagamento = url.searchParams.get("pagamento");
    const pedidos = demo.pedidos.filter(pedido => {
      if (status && pedido.status !== status) return false;
      if (pagamento && pedido.statusPagamento !== pagamento) return false;
      return true;
    });

    return paged(pedidos);
  }

  if (url.pathname === "/api/pedidos/manual" && method === "POST") {
    const cliente = demo.clientes.find(item => item.id === body.clienteId);
    if (!cliente) throw new Error("Cliente nao encontrado.");

    const pedido = createDemoOrder(
      cliente.id,
      cliente.nome,
      cliente.email,
      "Finalizado",
      body.itens.map(item => itemResponse(item.trufaId, item.quantidade))
    );
    pedido.dataCriacao = body.dataFinalizacao || new Date().toISOString();
    pedido.dataFinalizacao = pedido.dataCriacao;
    pedido.criadoPeloAdmin = true;
    pedido.observacao = body.observacao;
    demo.pedidos.unshift(pedido);
    return pedido;
  }

  const statusMatch = url.pathname.match(/^\/api\/pedidos\/(\d+)\/status$/);
  if (statusMatch && method === "PUT") {
    const pedido = findDemoOrder(statusMatch[1]);
    pedido.status = body.status;
    if (body.status === "Finalizado") {
      pedido.dataFinalizacao = new Date().toISOString();
      pedido.statusPagamento = "Pendente";
    }
    return null;
  }

  const paymentMatch = url.pathname.match(/^\/api\/pedidos\/(\d+)\/pagamento$/);
  if (paymentMatch && method === "PUT") {
    const pedido = findDemoOrder(paymentMatch[1]);
    pedido.statusPagamento = body.statusPagamento;
    pedido.dataPagamento = body.statusPagamento === "Pago"
      ? new Date().toISOString()
      : null;
    return null;
  }

  if (url.pathname === "/api/pedidos/dividas-clientes") {
    return debtByClient();
  }

  if (url.pathname === "/api/pedidos/relatorios/clientes-mais-compraram") {
    return ranking();
  }

  if (url.pathname === "/api/pedidos/dashboard") {
    const debts = debtByClient();
    return {
      pedidosPendentes: demo.pedidos.filter(pedido => pedido.status === "Pendente").length,
      pedidosEmPreparacao: demo.pedidos.filter(pedido => pedido.status === "EmPreparacao").length,
      pedidosProntos: demo.pedidos.filter(pedido => pedido.status === "Pronto").length,
      pedidosFinalizados: demo.pedidos.filter(pedido => pedido.status === "Finalizado").length,
      pedidosCancelados: demo.pedidos.filter(pedido => pedido.status === "Cancelado").length,
      clientesComDivida: debts.length,
      trufasBaixoEstoque: demo.trufas.filter(trufa => trufa.ativa && trufa.quantidadeEstoque <= 5).length,
      valorAReceber: debts.reduce((total, item) => total + item.totalPendente, 0),
      clientesMaisCompraram: ranking().slice(0, 5)
    };
  }

  throw new Error("Rota de previa nao configurada.");
}

function createDemoOrder(clienteId, nomeCliente, emailCliente, status, itens) {
  const pedido = {
    id: demo.nextOrderId++,
    clienteId,
    nomeCliente,
    emailCliente,
    dataCriacao: new Date().toISOString(),
    dataFinalizacao: status === "Finalizado" ? new Date().toISOString() : null,
    dataPagamento: null,
    criadoPeloAdmin: false,
    observacao: null,
    status,
    statusPagamento: "Pendente",
    valorTotal: 0,
    itens
  };

  recalcOrder(pedido);
  return pedido;
}

function recalcOrder(pedido) {
  pedido.valorTotal = pedido.itens.reduce((total, item) => {
    item.subtotal = item.quantidade * item.precoUnitario;
    return total + item.subtotal;
  }, 0);
}

function findDemoOrder(id) {
  const pedido = demo.pedidos.find(item => item.id === Number(id));
  if (!pedido) throw new Error("Pedido nao encontrado.");
  return pedido;
}

function paged(pedidos) {
  return {
    paginaAtual: 1,
    tamanhoPagina: 50,
    totalRegistros: pedidos.length,
    totalPaginas: 1,
    pedidos
  };
}

function debtByClient() {
  const map = new Map();
  demo.pedidos
    .filter(pedido => pedido.status === "Finalizado" && pedido.statusPagamento === "Pendente")
    .forEach(pedido => {
      const current = map.get(pedido.clienteId) || {
        clienteId: pedido.clienteId,
        nomeCliente: pedido.nomeCliente,
        emailCliente: pedido.emailCliente,
        totalPendente: 0,
        quantidadePedidosPendentes: 0
      };

      current.totalPendente += pedido.valorTotal;
      current.quantidadePedidosPendentes += 1;
      map.set(pedido.clienteId, current);
    });

  return [...map.values()].sort((a, b) => b.totalPendente - a.totalPendente);
}

function ranking() {
  const map = new Map();
  demo.pedidos
    .filter(pedido => pedido.status === "Finalizado")
    .forEach(pedido => {
      const current = map.get(pedido.clienteId) || {
        clienteId: pedido.clienteId,
        nomeCliente: pedido.nomeCliente,
        emailCliente: pedido.emailCliente,
        quantidadeTrufas: 0,
        valorTotal: 0
      };

      current.quantidadeTrufas += pedido.itens.reduce((total, item) => total + item.quantidade, 0);
      current.valorTotal += pedido.valorTotal;
      map.set(pedido.clienteId, current);
    });

  return [...map.values()].sort((a, b) =>
    b.quantidadeTrufas - a.quantidadeTrufas ||
    b.valorTotal - a.valorTotal
  );
}

function setToken(token) {
  state.token = token;
  if (token) {
    localStorage.setItem("trufas.token", token);
  } else {
    localStorage.removeItem("trufas.token");
  }
}

function setApiBase(value) {
  state.apiBase = value.replace(/\/$/, "");
  localStorage.setItem("trufas.apiBase", state.apiBase);
}

function setRoute(route) {
  state.route = route;
  renderApp();
}

function currentRoutes() {
  return isAdmin() ? adminRoutes : clientRoutes;
}

function renderNav() {
  const routes = currentRoutes();
  const html = routes.map(route => `
    <button class="nav-button ${state.route === route.id ? "active" : ""}"
      type="button" data-route="${route.id}">
      <span>${navPresentation[route.id]?.icon || route.icon}</span>
      <span>${navPresentation[route.id]?.label || route.label}</span>
    </button>
  `).join("");

  els.sideNav.innerHTML = html;
  els.bottomNav.innerHTML = html;
}

function pageTitle() {
  const route = currentRoutes().find(item => item.id === state.route);
  return route?.label || "Império das Trufas";
}

async function loadUser() {
  state.user = await api("/api/auth/me");
  state.route = isAdmin() ? "dashboard" : "catalogo";
}

async function init() {
  normalizeLocalhostOrigin();

  els.apiBaseInput.value = state.apiBase;

  if ("serviceWorker" in navigator) {
    navigator.serviceWorker.register("./sw.js").catch(() => {});
  }

  if (!state.token) {
    showAuth();
    return;
  }

  try {
    await loadUser();
    showApp();
    await renderApp();
  } catch {
    setToken(null);
    showAuth();
  }
}

function normalizeLocalhostOrigin() {
  if (window.location.hostname !== "127.0.0.1") {
    return;
  }

  const nextUrl = new URL(window.location.href);
  nextUrl.hostname = "localhost";
  window.location.replace(nextUrl.toString());
}

function pageTitle() {
  const route = currentRoutes().find(item => item.id === state.route);
  return navPresentation[route?.id]?.label || route?.label || "Imperio das Trufas";
}

function showAuth() {
  els.authView.classList.remove("hidden");
  els.appView.classList.add("hidden");
}

function showApp() {
  els.authView.classList.add("hidden");
  els.appView.classList.remove("hidden");
}

async function renderApp() {
  renderNav();
  els.pageTitle.textContent = pageTitle();
  els.roleLabel.textContent = isAdmin() ? "Administrador" : "Cliente";
  els.content.innerHTML = `<div class="panel empty">Carregando...</div>`;

  try {
    if (isAdmin()) {
      await renderAdminRoute();
    } else {
      await renderClientRoute();
    }
  } catch (error) {
    els.content.innerHTML = `
      <div class="panel empty">
        <strong>Não foi possível carregar.</strong>
        <p>${escapeHtml(error.message)}</p>
      </div>
    `;
  }
}

async function renderClientRoute() {
  if (state.route === "catalogo") return renderCatalog();
  if (state.route === "carrinho") return renderCart();
  if (state.route === "pedidos") return renderMyOrders();
  if (state.route === "pagamentos") return renderPayments();
  return renderProfile();
}

async function renderAdminRoute() {
  if (state.route === "dashboard") return renderDashboard();
  if (state.route === "admin-pedidos") return renderAdminOrders();
  if (state.route === "fiado") return renderManualDebt();
  if (state.route === "estoque") return renderStock();
  if (state.route === "clientes") return renderClients();
  return renderReports();
}

async function renderCatalog() {
  const trufas = await api("/api/trufas?disponivel=true");

  els.content.innerHTML = `
    <div class="grid">
      ${trufas.map(trufa => productCard(trufa)).join("") || empty("Nenhuma trufa disponível.")}
    </div>
  `;
}

function productCard(trufa) {
  const quantity = state.quantities[trufa.id] || 1;
  const img = trufa.imagemUrl || "assets/mascot.png";

  return `
    <article class="product-card">
      <img src="${escapeHtml(img)}" alt="${escapeHtml(trufa.sabor)}">
      <div class="product-info">
        <h3>${escapeHtml(trufa.sabor)}</h3>
        <p>${escapeHtml(trufa.descricao || "Trufa artesanal do Império.")}</p>
        <div class="price">${formatMoney(trufa.preco)}</div>
        <div class="stock">Estoque: ${trufa.quantidadeEstoque}</div>
        <div class="actions">
          <div class="quantity">
            <button type="button" data-action="qty-dec" data-id="${trufa.id}">−</button>
            <span>${quantity}</span>
            <button type="button" data-action="qty-inc" data-id="${trufa.id}">+</button>
          </div>
          <button class="primary-button" type="button" data-action="add-cart" data-id="${trufa.id}">
            Adicionar
          </button>
        </div>
      </div>
    </article>
  `;
}

async function renderCart() {
  let carrinho = null;

  try {
    carrinho = await api("/api/pedidos/carrinho");
  } catch (error) {
    els.content.innerHTML = empty("Seu carrinho está vazio.");
    return;
  }

  els.content.innerHTML = `
    <section class="panel">
      <div class="row-head">
        <div>
          <h3>Carrinho</h3>
          <p class="meta">O pedido será enviado para o admin confirmar.</p>
        </div>
        <strong class="price">${formatMoney(carrinho.valorTotal)}</strong>
      </div>
      <div class="list">
        ${carrinho.itens.map(item => `
          <div class="list-row">
            <div class="row-head">
              <div>
                <strong>${escapeHtml(item.sabor)}</strong>
                <div class="meta">${formatMoney(item.precoUnitario)} cada</div>
              </div>
              <strong>${formatMoney(item.subtotal)}</strong>
            </div>
            <div class="actions">
              <div class="quantity">
                <button type="button" data-action="cart-dec" data-id="${item.trufaId}" data-q="${item.quantidade}">−</button>
                <span>${item.quantidade}</span>
                <button type="button" data-action="cart-inc" data-id="${item.trufaId}" data-q="${item.quantidade}">+</button>
              </div>
              <button class="danger-button" type="button" data-action="cart-remove" data-id="${item.trufaId}">Remover</button>
            </div>
          </div>
        `).join("")}
      </div>
      <button class="primary-button" type="button" data-action="send-order">Enviar pedido</button>
    </section>
  `;
}

async function renderMyOrders() {
  const data = await api("/api/pedidos/meus?tamanhoPagina=50");
  els.content.innerHTML = `
    <div class="list">
      ${data.pedidos.map(orderRow).join("") || empty("Você ainda não enviou pedidos.")}
    </div>
  `;
}

async function renderPayments() {
  const [divida, pedidos] = await Promise.all([
    api("/api/pedidos/minha-divida"),
    api("/api/pedidos/meus?status=Finalizado&tamanhoPagina=50")
  ]);

  els.content.innerHTML = `
    <section class="grid two">
      <div class="card stat-card">
        <span>Total pendente</span>
        <strong>${formatMoney(divida.totalPendente)}</strong>
      </div>
      <div class="card stat-card">
        <span>Pedidos pendentes</span>
        <strong>${divida.quantidadePedidosPendentes}</strong>
      </div>
    </section>
    <section class="list">
      ${pedidos.pedidos.map(orderRow).join("") || empty("Nenhum pagamento registrado.")}
    </section>
  `;
}

function orderRow(pedido) {
  return `
    <article class="list-row">
      <div class="row-head">
        <div>
          <strong>Pedido #${pedido.id}</strong>
          <div class="meta">${formatDateTime(pedido.dataFinalizacao || pedido.dataCriacao)}</div>
          ${pedido.criadoPeloAdmin ? `<div class="meta">Lançado pelo admin</div>` : ""}
        </div>
        <div class="actions">
          ${statusPill(pedido.status)}
          ${statusPill(pedido.statusPagamento)}
        </div>
      </div>
      <div class="meta">
        ${pedido.itens.map(item => `${escapeHtml(item.sabor)} (${item.quantidade})`).join(" • ")}
      </div>
      ${pedido.observacao ? `<p class="meta">${escapeHtml(pedido.observacao)}</p>` : ""}
      <strong>${formatMoney(pedido.valorTotal)}</strong>
    </article>
  `;
}

function renderProfile() {
  els.content.innerHTML = `
    <section class="panel">
      <div class="brand-lockup">
        <img class="brand-mascot" src="assets/mascot.png" alt="">
        <div>
          <h3>${escapeHtml(state.user.nome)}</h3>
          <p class="meta">${escapeHtml(state.user.email)}</p>
          <span class="pill">${escapeHtml(state.user.perfis.join(", "))}</span>
        </div>
      </div>
      <button class="ghost-button" type="button" data-action="logout">Sair</button>
    </section>
  `;
}

async function renderDashboard() {
  const data = await api("/api/pedidos/dashboard");
  els.content.innerHTML = `
    <section class="grid three">
      ${stat("Pedidos pendentes", data.pedidosPendentes)}
      ${stat("A receber", formatMoney(data.valorAReceber))}
      ${stat("Baixo estoque", data.trufasBaixoEstoque)}
    </section>
    <section class="grid two">
      <div class="panel">
        <h3>Status dos pedidos</h3>
        <div class="grid two">
          ${stat("Em preparo", data.pedidosEmPreparacao)}
          ${stat("Prontos", data.pedidosProntos)}
          ${stat("Finalizados", data.pedidosFinalizados)}
          ${stat("Cancelados", data.pedidosCancelados)}
        </div>
      </div>
      <div class="panel">
        <h3>Mais compraram</h3>
        ${barChart(data.clientesMaisCompraram)}
      </div>
    </section>
  `;
}

function stat(label, value) {
  return `
    <div class="card stat-card">
      <span>${escapeHtml(label)}</span>
      <strong>${escapeHtml(value)}</strong>
    </div>
  `;
}

function barChart(items) {
  if (!items.length) return empty("Sem dados para o gráfico.");
  const max = Math.max(...items.map(item => item.quantidadeTrufas), 1);

  return `
    <div class="bar-chart">
      ${items.map(item => `
        <div class="bar-row">
          <strong>${escapeHtml(item.nomeCliente)}</strong>
          <div class="bar-track">
            <div class="bar-fill" style="width:${Math.max(8, item.quantidadeTrufas / max * 100)}%"></div>
          </div>
          <span>${item.quantidadeTrufas}</span>
        </div>
      `).join("")}
    </div>
  `;
}

async function renderAdminOrders() {
  const params = new URLSearchParams({ tamanhoPagina: "50" });
  if (state.filters.pedidosStatus) params.set("status", state.filters.pedidosStatus);
  if (state.filters.pedidosPagamento) params.set("pagamento", state.filters.pedidosPagamento);
  const data = await api(`/api/pedidos?${params}`);

  els.content.innerHTML = `
    <section class="panel">
      <form class="form-grid grid two" data-form="order-filters">
        <label>
          <span>Status</span>
          <select name="status">
            ${option("", "Todos", state.filters.pedidosStatus)}
            ${["Pendente", "EmPreparacao", "Pronto", "Finalizado", "Cancelado"].map(v => option(v, v, state.filters.pedidosStatus)).join("")}
          </select>
        </label>
        <label>
          <span>Pagamento</span>
          <select name="pagamento">
            ${option("", "Todos", state.filters.pedidosPagamento)}
            ${["Pendente", "Pago"].map(v => option(v, v, state.filters.pedidosPagamento)).join("")}
          </select>
        </label>
        <button class="secondary-button" type="submit">Filtrar</button>
      </form>
    </section>
    <section class="table-wrap panel">
      <table>
        <thead>
          <tr>
            <th>Pedido</th>
            <th>Cliente</th>
            <th>Itens</th>
            <th>Total</th>
            <th>Status</th>
            <th>Pagamento</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          ${data.pedidos.map(adminOrderRow).join("") || `<tr><td colspan="7">Nenhum pedido encontrado.</td></tr>`}
        </tbody>
      </table>
    </section>
  `;
}

function adminOrderRow(pedido) {
  return `
    <tr>
      <td>#${pedido.id}<br><span class="meta">${formatDateTime(pedido.dataCriacao)}</span></td>
      <td>${escapeHtml(pedido.nomeCliente)}<br><span class="meta">${escapeHtml(pedido.emailCliente)}</span></td>
      <td>${pedido.itens.map(item => `${escapeHtml(item.sabor)} (${item.quantidade})`).join("<br>")}</td>
      <td>${formatMoney(pedido.valorTotal)}</td>
      <td>${statusPill(pedido.status)}</td>
      <td>${statusPill(pedido.statusPagamento)}</td>
      <td>
        ${adminOrderActions(pedido)}
      </td>
    </tr>
  `;
}

function adminOrderActions(pedido) {
  const statusButtons = [
    ["EmPreparacao", "Em preparo"],
    ["Pronto", "Pronto"],
    ["Finalizado", "Finalizar"],
    ["Cancelado", "Cancelar"]
  ]
    .filter(([status]) => status !== pedido.status)
    .map(([status, label]) => `
      <button class="secondary-button" type="button"
        data-action="set-status" data-id="${pedido.id}" data-status="${status}">
        ${label}
      </button>
    `)
    .join("");

  const paymentButtons = pedido.status === "Finalizado"
    ? `
      <button class="primary-button" type="button"
        data-action="set-payment" data-id="${pedido.id}" data-payment="Pago">
        Marcar pago
      </button>
      <button class="ghost-button" type="button"
        data-action="set-payment" data-id="${pedido.id}" data-payment="Pendente">
        Marcar pendente
      </button>
    `
    : "";

  return `<div class="actions">${statusButtons}${paymentButtons}</div>`;
}

async function renderManualDebt() {
  const [clientes, trufas] = await Promise.all([
    api("/api/auth/clientes"),
    api("/api/trufas?disponivel=true")
  ]);

  els.content.innerHTML = `
    <section class="panel">
      <form class="form-grid" data-form="manual-order">
        <div class="grid two">
          <label>
            <span>Cliente</span>
            <select name="clienteId" required>
              <option value="">Selecione</option>
              ${clientes.map(cliente => `
                <option value="${cliente.id}" ${state.manualDraft.clienteId === cliente.id ? "selected" : ""}>
                  ${escapeHtml(cliente.nome)} - ${escapeHtml(cliente.email)}
                </option>
              `).join("")}
            </select>
          </label>
          <label>
            <span>Data e horário</span>
            <input name="dataFinalizacao" type="datetime-local" value="${escapeHtml(state.manualDraft.dataFinalizacao)}">
          </label>
        </div>
        <label>
          <span>Observação</span>
          <textarea name="observacao">${escapeHtml(state.manualDraft.observacao)}</textarea>
        </label>
        <div class="list">
          ${state.manualItems.map((item, index) => manualItemRow(item, index, trufas)).join("")}
        </div>
        <div class="actions">
          <button class="secondary-button" type="button" data-action="manual-add-item">Adicionar trufa</button>
          <button class="primary-button" type="submit">Salvar fiado</button>
        </div>
      </form>
    </section>
  `;
}

function manualItemRow(item, index, trufas) {
  return `
    <div class="list-row">
      <div class="grid two">
        <label>
          <span>Trufa</span>
          <select name="trufaId-${index}" data-manual-field="trufaId" data-index="${index}" required>
            <option value="">Selecione</option>
            ${trufas.map(trufa => `<option value="${trufa.id}" ${String(item.trufaId) === String(trufa.id) ? "selected" : ""}>${escapeHtml(trufa.sabor)} - ${formatMoney(trufa.preco)}</option>`).join("")}
          </select>
        </label>
        <label>
          <span>Quantidade</span>
          <input name="quantidade-${index}" data-manual-field="quantidade" data-index="${index}" type="number" min="1" value="${item.quantidade}" required>
        </label>
      </div>
      <button class="danger-button" type="button" data-action="manual-remove-item" data-index="${index}">Remover</button>
    </div>
  `;
}

async function renderStock() {
  const trufas = await api("/api/trufas?incluirInativas=true");

  els.content.innerHTML = `
    <section class="panel">
      <h3>Adicionar sabor</h3>
      ${trufaForm("create-trufa")}
    </section>
    <section class="grid">
      ${trufas.map(trufa => `
        <article class="product-card">
          <img src="${escapeHtml(trufa.imagemUrl || "assets/mascot.png")}" alt="${escapeHtml(trufa.sabor)}">
          <div class="product-info">
            <h3>${escapeHtml(trufa.sabor)}</h3>
            <p>${escapeHtml(trufa.descricao || "")}</p>
            <div class="price">${formatMoney(trufa.preco)}</div>
            <div class="stock">Estoque: ${trufa.quantidadeEstoque}</div>
            <form class="actions" data-form="stock" data-id="${trufa.id}">
              <input name="quantidadeEstoque" type="number" min="0" value="${trufa.quantidadeEstoque}">
              <button class="secondary-button" type="submit">Salvar estoque</button>
            </form>
            <details>
              <summary>Editar</summary>
              ${trufaForm("edit-trufa", trufa)}
            </details>
          </div>
        </article>
      `).join("") || empty("Nenhuma trufa cadastrada.")}
    </section>
  `;
}

function trufaForm(formName, trufa = {}) {
  return `
    <form class="form-grid" data-form="${formName}" ${trufa.id ? `data-id="${trufa.id}"` : ""}>
      <div class="grid two">
        <label>
          <span>Sabor</span>
          <input name="sabor" value="${escapeHtml(trufa.sabor || "")}" required>
        </label>
        <label>
          <span>Preço</span>
          <input name="preco" type="number" min="0.01" step="0.01" value="${trufa.preco || ""}" required>
        </label>
      </div>
      <label>
        <span>Descrição</span>
        <textarea name="descricao">${escapeHtml(trufa.descricao || "")}</textarea>
      </label>
      <div class="grid two">
        <label>
          <span>Estoque</span>
          <input name="quantidadeEstoque" type="number" min="0" value="${trufa.quantidadeEstoque ?? 0}" required>
        </label>
        <label>
          <span>Imagem URL</span>
          <input name="imagemUrl" type="url" value="${escapeHtml(trufa.imagemUrl || "")}">
        </label>
      </div>
      <label>
        <span>Status</span>
        <select name="ativa">
          <option value="true" ${trufa.ativa !== false ? "selected" : ""}>Ativa</option>
          <option value="false" ${trufa.ativa === false ? "selected" : ""}>Inativa</option>
        </select>
      </label>
      <button class="primary-button" type="submit">Salvar</button>
    </form>
  `;
}

async function renderClients() {
  const [clientes, dividas] = await Promise.all([
    api("/api/auth/clientes"),
    api("/api/pedidos/dividas-clientes")
  ]);

  const debtByClient = new Map(dividas.map(item => [item.clienteId, item]));

  els.content.innerHTML = `
    <section class="list">
      ${clientes.map(cliente => {
        const debt = debtByClient.get(cliente.id);
        return `
          <article class="list-row">
            <div class="row-head">
              <div>
                <strong>${escapeHtml(cliente.nome)}</strong>
                <div class="meta">${escapeHtml(cliente.email)}</div>
              </div>
              <span class="pill ${debt ? "warning" : "success"}">${debt ? "Devendo" : "Em dia"}</span>
            </div>
            <strong>${formatMoney(debt?.totalPendente || 0)}</strong>
          </article>
        `;
      }).join("") || empty("Nenhum cliente cadastrado.")}
    </section>
  `;
}

async function renderReports() {
  const ranking = await api("/api/pedidos/relatorios/clientes-mais-compraram?limite=20");
  els.content.innerHTML = `
    <section class="panel">
      <h3>Clientes que mais compraram</h3>
      ${barChart(ranking)}
    </section>
    <section class="table-wrap panel">
      <table>
        <thead>
          <tr>
            <th>Cliente</th>
            <th>Quantidade</th>
            <th>Total</th>
          </tr>
        </thead>
        <tbody>
          ${ranking.map(item => `
            <tr>
              <td>${escapeHtml(item.nomeCliente)}<br><span class="meta">${escapeHtml(item.emailCliente)}</span></td>
              <td>${item.quantidadeTrufas}</td>
              <td>${formatMoney(item.valorTotal)}</td>
            </tr>
          `).join("") || `<tr><td colspan="3">Sem dados.</td></tr>`}
        </tbody>
      </table>
    </section>
  `;
}

function option(value, label, selected) {
  return `<option value="${value}" ${value === selected ? "selected" : ""}>${label}</option>`;
}

function empty(message) {
  return `<div class="panel empty">${escapeHtml(message)}</div>`;
}

document.querySelector("#login-tab").addEventListener("click", () => {
  document.querySelector("#login-tab").classList.add("active");
  document.querySelector("#register-tab").classList.remove("active");
  document.querySelector("#login-form").classList.remove("hidden");
  document.querySelector("#register-form").classList.add("hidden");
});

document.querySelector("#register-tab").addEventListener("click", () => {
  document.querySelector("#register-tab").classList.add("active");
  document.querySelector("#login-tab").classList.remove("active");
  document.querySelector("#register-form").classList.remove("hidden");
  document.querySelector("#login-form").classList.add("hidden");
});

document.querySelector("#preview-client-button").addEventListener("click", async () => {
  startPreview("Cliente");
  await renderApp();
});

document.querySelector("#preview-admin-button").addEventListener("click", async () => {
  startPreview("Administrador");
  await renderApp();
});

els.apiBaseInput.addEventListener("change", event => {
  setApiBase(event.target.value);
  showToast("Endereço da API salvo.");
});

document.querySelector("#login-form").addEventListener("submit", async event => {
  event.preventDefault();
  setApiBase(els.apiBaseInput.value);
  const form = new FormData(event.currentTarget);

  try {
    state.preview = false;
    const data = await api("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({
        email: form.get("email"),
        senha: form.get("senha")
      })
    });
    setToken(data.token);
    state.user = data;
    state.route = data.perfis.includes("Administrador") ? "dashboard" : "catalogo";
    showApp();
    await renderApp();
  } catch (error) {
    showToast(error.message);
  }
});

document.querySelector("#register-form").addEventListener("submit", async event => {
  event.preventDefault();
  setApiBase(els.apiBaseInput.value);
  const form = new FormData(event.currentTarget);

  try {
    state.preview = false;
    if (form.get("senha") !== form.get("confirmarSenha")) {
      showToast("As senhas não conferem.");
      return;
    }

    await api("/api/auth/cadastrar", {
      method: "POST",
      body: JSON.stringify({
        nome: form.get("nome"),
        email: form.get("email"),
        senha: form.get("senha")
      })
    });
    showToast("Conta criada. Entrando...");
    const data = await api("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({
        email: form.get("email"),
        senha: form.get("senha")
      })
    });
    setToken(data.token);
    state.user = data;
    state.route = "catalogo";
    showApp();
    await renderApp();
  } catch (error) {
    showToast(error.message);
  }
});

document.querySelector("#logout-button").addEventListener("click", logout);
document.querySelector("#refresh-button").addEventListener("click", renderApp);

document.body.addEventListener("click", async event => {
  const routeButton = event.target.closest("[data-route]");
  if (routeButton) {
    setRoute(routeButton.dataset.route);
    return;
  }

  const button = event.target.closest("[data-action]");
  if (!button) return;

  const action = button.dataset.action;

  try {
    if (action === "logout") logout();
    if (action === "qty-inc") await updateLocalQuantity(button.dataset.id, 1);
    if (action === "qty-dec") await updateLocalQuantity(button.dataset.id, -1);
    if (action === "add-cart") await addToCart(button.dataset.id);
    if (action === "cart-inc") await updateCart(button.dataset.id, Number(button.dataset.q) + 1);
    if (action === "cart-dec") await updateCart(button.dataset.id, Number(button.dataset.q) - 1);
    if (action === "cart-remove") await removeCartItem(button.dataset.id);
    if (action === "send-order") await sendOrder();
    if (action === "set-status") await setOrderStatus(button.dataset.id, button.dataset.status);
    if (action === "set-payment") await setPayment(button.dataset.id, button.dataset.payment);
    if (action === "manual-add-item") await addManualItem();
    if (action === "manual-remove-item") await removeManualItem(Number(button.dataset.index));
  } catch (error) {
    showToast(error.message);
  }
});

els.content.addEventListener("change", event => {
  const manualForm = event.target.closest('[data-form="manual-order"]');
  if (manualForm) {
    saveManualDraft(manualForm);
  }

  const field = event.target.closest("[data-manual-field]");
  if (!field) return;

  const index = Number(field.dataset.index);
  const key = field.dataset.manualField;
  state.manualItems[index][key] = key === "quantidade"
    ? Number(field.value)
    : field.value;
});

els.content.addEventListener("input", event => {
  const manualForm = event.target.closest('[data-form="manual-order"]');
  if (manualForm) {
    saveManualDraft(manualForm);
  }
});

els.content.addEventListener("submit", async event => {
  event.preventDefault();
  const form = event.target;
  const name = form.dataset.form;

  try {
    if (name === "order-filters") {
      const data = new FormData(form);
      state.filters.pedidosStatus = data.get("status");
      state.filters.pedidosPagamento = data.get("pagamento");
      await renderApp();
    }

    if (name === "manual-order") await submitManualOrder(form);
    if (name === "stock") await submitStock(form);
    if (name === "create-trufa") await submitTrufa(form, "POST", "/api/trufas");
    if (name === "edit-trufa") await submitTrufa(form, "PUT", `/api/trufas/${form.dataset.id}`);
  } catch (error) {
    showToast(error.message);
  }
});

async function updateLocalQuantity(id, delta) {
  state.quantities[id] = Math.max(1, (state.quantities[id] || 1) + delta);
  await renderCatalog();
}

async function addToCart(id) {
  await api("/api/pedidos/carrinho/itens", {
    method: "POST",
    body: JSON.stringify({
      trufaId: Number(id),
      quantidade: state.quantities[id] || 1
    })
  });
  showToast("Adicionado ao carrinho.");
}

async function updateCart(id, quantity) {
  if (quantity < 1) {
    await removeCartItem(id);
    return;
  }

  await api(`/api/pedidos/carrinho/itens/${id}`, {
    method: "PUT",
    body: JSON.stringify({ quantidade: quantity })
  });
  await renderCart();
}

async function removeCartItem(id) {
  await api(`/api/pedidos/carrinho/itens/${id}`, { method: "DELETE" });
  await renderCart();
}

async function sendOrder() {
  await api("/api/pedidos/carrinho/finalizar", { method: "POST" });
  showToast("Pedido enviado.");
  state.route = "pedidos";
  await renderApp();
}

async function setOrderStatus(id, status) {
  await api(`/api/pedidos/${id}/status`, {
    method: "PUT",
    body: JSON.stringify({ status })
  });
  showToast("Status atualizado.");
  await renderApp();
}

async function setPayment(id, statusPagamento) {
  await api(`/api/pedidos/${id}/pagamento`, {
    method: "PUT",
    body: JSON.stringify({ statusPagamento })
  });
  showToast("Pagamento atualizado.");
  await renderApp();
}

async function addManualItem() {
  saveManualDraft(document.querySelector('[data-form="manual-order"]'));
  state.manualItems.push({ trufaId: "", quantidade: 1 });
  await renderManualDebt();
}

async function removeManualItem(index) {
  saveManualDraft(document.querySelector('[data-form="manual-order"]'));
  state.manualItems.splice(index, 1);
  if (!state.manualItems.length) {
    state.manualItems.push({ trufaId: "", quantidade: 1 });
  }
  await renderManualDebt();
}

function saveManualDraft(form) {
  if (!form) {
    return;
  }

  const data = new FormData(form);
  state.manualDraft = {
    clienteId: String(data.get("clienteId") || ""),
    dataFinalizacao: String(data.get("dataFinalizacao") || ""),
    observacao: String(data.get("observacao") || "")
  };
}

async function submitManualOrder(form) {
  const data = new FormData(form);
  const items = state.manualItems
    .filter(item => item.trufaId && item.quantidade > 0)
    .map(item => ({
      trufaId: Number(item.trufaId),
      quantidade: Number(item.quantidade)
    }));

  await api("/api/pedidos/manual", {
    method: "POST",
    body: JSON.stringify({
      clienteId: data.get("clienteId"),
      dataFinalizacao: data.get("dataFinalizacao")
        ? new Date(data.get("dataFinalizacao")).toISOString()
        : null,
      observacao: data.get("observacao"),
      itens: items
    })
  });

  state.manualDraft = {
    clienteId: "",
    dataFinalizacao: "",
    observacao: ""
  };
  state.manualItems = [{ trufaId: "", quantidade: 1 }];
  showToast("Fiado lançado.");
  await renderManualDebt();
}

async function submitStock(form) {
  await api(`/api/trufas/${form.dataset.id}/estoque`, {
    method: "PATCH",
    body: JSON.stringify({
      quantidadeEstoque: Number(new FormData(form).get("quantidadeEstoque"))
    })
  });
  showToast("Estoque atualizado.");
  await renderStock();
}

async function submitTrufa(form, method, path) {
  const data = new FormData(form);

  await api(path, {
    method,
    body: JSON.stringify({
      sabor: data.get("sabor"),
      descricao: data.get("descricao") || null,
      preco: Number(data.get("preco")),
      quantidadeEstoque: Number(data.get("quantidadeEstoque")),
      ativa: data.get("ativa") === "true",
      imagemUrl: data.get("imagemUrl") || null
    })
  });

  showToast("Trufa salva.");
  await renderStock();
}

function logout() {
  state.preview = false;
  setToken(null);
  state.user = null;
  showAuth();
}

function startPreview(role) {
  state.preview = true;
  setToken(null);

  if (role === "Administrador") {
    state.user = {
      id: "admin-preview",
      nome: "Admin Preview",
      email: "admin@imperio.local",
      perfis: ["Administrador"]
    };
    state.route = "dashboard";
  } else {
    state.user = {
      id: "cliente-1",
      nome: "Juliana Souza",
      email: "juliana@email.com",
      perfis: ["Cliente"]
    };
    state.route = "catalogo";
  }

  showApp();
  showToast("Modo previa ativado.");
}

init();
