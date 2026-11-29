document.addEventListener('DOMContentLoaded', () => {
    const output = document.getElementById('reportOutput');
    const message = document.getElementById('reportMessage');
    const tabs = [...document.querySelectorAll('.report-tab')];
    const propertySelect = document.getElementById('filterProperty');
    const cultureSelect = document.getElementById('filterCulture');
    const fieldSelect = document.getElementById('filterField');
    let options = { propriedades: [], talhoes: [], culturas: [] };
    let currentReport = 'propriedades';

    const reportNames = {
        propriedades: 'Propriedades e talhões',
        plantios: 'Plantios e situação das culturas',
        colheitas: 'Colheitas e produção agrícola',
        insumos: 'Estoque e aplicação de insumos',
        custos: 'Custos e eficiência da produção'
    };

    function escapeHtml(value) {
        return String(value ?? '')
            .replaceAll('&', '&amp;')
            .replaceAll('<', '&lt;')
            .replaceAll('>', '&gt;')
            .replaceAll('"', '&quot;')
            .replaceAll("'", '&#039;');
    }

    function number(value, decimals = 2) {
        if (value === null || value === undefined || value === '') return '—';
        return Number(value).toLocaleString('pt-BR', {
            minimumFractionDigits: 0,
            maximumFractionDigits: decimals
        });
    }

    function date(value) {
        if (!value) return '—';
        const [year, month, day] = String(value).slice(0, 10).split('-');
        return year && month && day ? `${day}/${month}/${year}` : '—';
    }

    function showMessage(text, loading = false) {
        message.textContent = text;
        message.classList.toggle('loading', loading);
        message.hidden = !text;
    }

    function summary(items) {
        return `<div class="report-summary">${items.map(([label, value]) => `
            <article class="report-summary-card">
                <span>${escapeHtml(label)}</span>
                <strong>${escapeHtml(value)}</strong>
            </article>
        `).join('')}</div>`;
    }

    function table(title, columns, rows) {
        const body = rows.length
            ? rows.map(row => `<tr>${row.map(cell => `<td>${cell}</td>`).join('')}</tr>`).join('')
            : `<tr><td class="report-empty" colspan="${columns.length}">Nenhum registro encontrado para os filtros selecionados.</td></tr>`;

        return `<section class="report-panel">
            <h2>${escapeHtml(title)}</h2>
            <div class="report-table-wrap">
                <table class="report-table">
                    <thead><tr>${columns.map(x => `<th>${escapeHtml(x)}</th>`).join('')}</tr></thead>
                    <tbody>${body}</tbody>
                </table>
            </div>
        </section>`;
    }

    function chart(title, items, format = number) {
        if (!items.length) return '';
        const visibleItems = items.slice(0, 10);
        const max = Math.max(...visibleItems.map(x => Number(x.quantidade) || 0), 1);
        const rows = visibleItems.map(item => {
            const value = Number(item.quantidade) || 0;
            const width = Math.max(value > 0 ? 2 : 0, Math.min(100, value / max * 100));
            return `<div class="report-chart-row">
                <span class="report-chart-label" title="${escapeHtml(item.nome)}">${escapeHtml(item.nome)}</span>
                <span class="report-chart-track"><span class="report-chart-fill" style="display:block;width:${width}%"></span></span>
                <span class="report-chart-value">${escapeHtml(format(value))}</span>
            </div>`;
        }).join('');
        return `<section class="report-panel"><h2>${escapeHtml(title)}</h2><div class="report-chart">${rows}</div></section>`;
    }

    function renderProperties(rows) {
        const areaTotal = rows.reduce((sum, row) => sum + Number(row.areaTotal || 0), 0);
        const occupied = rows.reduce((sum, row) => sum + Number(row.areaOcupada || 0), 0);
        const fieldCount = rows.reduce((sum, row) => sum + Number(row.quantidadeTalhoes || 0), 0);
        const utilization = areaTotal > 0 ? occupied / areaTotal * 100 : 0;
        output.innerHTML = summary([
            ['Propriedades', number(rows.length, 0)],
            ['Talhões', number(fieldCount, 0)],
            ['Área total cadastrada', number(areaTotal)],
            ['Área ocupada', number(occupied)],
            ['Utilização geral', `${number(utilization)}%`]
        ]) + table('Distribuição de áreas', [
            'Produtor', 'Propriedade', 'Área total', 'Talhões', 'Área ocupada', 'Área não ocupada', 'Utilização'
        ], rows.map(x => [
            escapeHtml(x.produtor), escapeHtml(x.propriedade), number(x.areaTotal),
            number(x.quantidadeTalhoes, 0), number(x.areaOcupada), number(x.areaNaoOcupada),
            `${number(x.percentualUtilizacao)}%`
        ])) + chart('Utilização por propriedade', rows.map(x => ({
            nome: x.propriedade,
            quantidade: x.percentualUtilizacao
        })), value => `${number(value)}%`);
    }

    function renderPlantings(rows) {
        const cost = rows.reduce((sum, row) => sum + Number(row.custoProducao || 0), 0);
        const statuses = Object.entries(rows.reduce((acc, row) => {
            const status = row.status || 'Sem status';
            acc[status] = (acc[status] || 0) + 1;
            return acc;
        }, {})).map(([nome, quantidade]) => ({ nome, quantidade }));
        output.innerHTML = summary([
            ['Plantios', number(rows.length, 0)],
            ['Custo estimado total', number(cost)]
        ]) + table('Plantios e previsão de colheita', [
            'Propriedade', 'Talhão', 'Cultura', 'Plantio', 'Colheita prevista',
            'Produtividade estimada', 'Custo estimado', 'Status'
        ], rows.map(x => [
            escapeHtml(x.propriedade), escapeHtml(x.talhao), escapeHtml(x.cultura),
            date(x.dataPlantio), date(x.dataPrevistaColheita), number(x.produtividadeEstimada),
            number(x.custoProducao), escapeHtml(x.status)
        ])) + chart('Plantios por status', statuses, value => number(value, 0));
    }

    function renderHarvests(data) {
        const rows = data.colheitas || [];
        const total = rows.reduce((sum, row) => sum + Number(row.producaoTotal || 0), 0);
        output.innerHTML = summary([
            ['Registros de colheita', number(rows.length, 0)],
            ['Produção total', number(total)]
        ]) + table('Colheitas registradas', [
            'Cultura', 'Propriedade', 'Talhão', 'Data', 'Produção total', 'Produtividade estimada'
        ], rows.map(x => [
            escapeHtml(x.cultura), escapeHtml(x.propriedade), escapeHtml(x.talhao),
            date(x.dataColheita), number(x.producaoTotal), number(x.produtividadeEstimada)
        ])) + table('Produção por cultura', ['Cultura', 'Produção total'],
            (data.porCultura || []).map(x => [escapeHtml(x.nome), number(x.quantidade)])) +
            table('Produção por período', ['Período', 'Produção total'],
                (data.porPeriodo || []).map(x => [escapeHtml(x.nome), number(x.quantidade)])) +
            chart('Produção por cultura', data.porCultura || []);
    }

    function renderInputs(data) {
        const rows = data.aplicacoes || [];
        const inventory = [...new Map(rows.map(x => [x.insumoId, x])).values()];
        const lowStock = inventory.filter(x => x.estoqueBaixo).length;
        const appliedTotal = (data.porInsumo || []).reduce((sum, x) => sum + Number(x.quantidade || 0), 0);
        output.innerHTML = summary([
            ['Insumos cadastrados', number(inventory.length, 0)],
            ['Abaixo do estoque mínimo', number(lowStock, 0)],
            ['Quantidade aplicada no período', number(appliedTotal)]
        ]) + table('Estoque disponível', [
            'Insumo', 'Tipo', 'Unidade', 'Estoque', 'Estoque mínimo', 'Situação'
        ], inventory.map(x => [
            escapeHtml(x.insumo), escapeHtml(x.tipo), escapeHtml(x.unidadeMedida),
            number(x.estoque), number(x.estoqueMinimo),
            x.estoqueBaixo ? '<span class="low-stock">Baixo</span>' : 'Adequado'
        ])) + table('Aplicações nos talhões das suas propriedades', [
            'Insumo', 'Data', 'Propriedade', 'Talhão', 'Quantidade aplicada', 'Unidade'
        ], rows.filter(x => x.dataAplicacao).map(x => [
            escapeHtml(x.insumo), date(x.dataAplicacao), escapeHtml(x.propriedade),
            escapeHtml(x.talhao), number(x.quantidadeAplicada), escapeHtml(x.unidadeMedida)
        ])) + chart('Quantidade aplicada por insumo', data.porInsumo || []);
    }

    function renderCosts(data) {
        const rows = data.plantios || [];
        const totalCost = rows.reduce((sum, x) => sum + Number(x.custoEstimado || 0), 0);
        const production = rows.reduce((sum, x) => sum + Number(x.producaoTotal || 0), 0);
        output.innerHTML = summary([
            ['Plantios no período', number(rows.length, 0)],
            ['Custo estimado total', number(totalCost)],
            ['Produção colhida vinculada', number(production)],
            ['Custo por unidade produzida', 'N/D — unidade não definida']
        ]) + table('Comparação de custos por plantio', [
            'Propriedade', 'Talhão', 'Cultura', 'Data do plantio',
            'Custo estimado', 'Produção colhida', 'Custo por unidade'
        ], rows.map(x => [
            escapeHtml(x.propriedade), escapeHtml(x.talhao), escapeHtml(x.cultura),
            date(x.dataPlantio), number(x.custoEstimado), number(x.producaoTotal),
            'N/D — unidade não definida'
        ])) + table('Custo estimado por cultura e período', ['Cultura e período', 'Custo estimado'],
            (data.porCulturaEPeriodo || []).map(x => [escapeHtml(x.nome), number(x.quantidade)])) +
            chart('Custos estimados por cultura e período', data.porCulturaEPeriodo || []);
    }

    function render(data) {
        switch (currentReport) {
            case 'propriedades': renderProperties(data); break;
            case 'plantios': renderPlantings(data); break;
            case 'colheitas': renderHarvests(data); break;
            case 'insumos': renderInputs(data); break;
            case 'custos': renderCosts(data); break;
        }
    }

    function refreshFields() {
        const propertyId = propertySelect.value;
        const fields = options.talhoes.filter(x => !propertyId || x.propriedadeId === propertyId);
        const selected = fieldSelect.value;
        fieldSelect.innerHTML = '<option value="">Todos</option>' +
            fields.map(x => `<option value="${escapeHtml(x.id)}">${escapeHtml(x.nome)}</option>`).join('');
        if (fields.some(x => x.id === selected)) fieldSelect.value = selected;
    }

    async function loadOptions() {
        const token = localStorage.getItem('token');
        const response = await fetch('/Reports/Filters', {
            headers: token ? { Authorization: `Bearer ${token}` } : {}
        });
        if (!response.ok) throw new Error(response.status === 401
            ? 'Sua sessão expirou. Entre novamente para consultar os relatórios.'
            : `Não foi possível carregar os filtros (HTTP ${response.status}).`);

        options = await response.json();
        document.getElementById('reportsUser').textContent =
            `Relatórios para ${options.nomeUsuario || 'o usuário autenticado'} e suas propriedades.`;
        propertySelect.innerHTML = '<option value="">Todas</option>' +
            options.propriedades.map(x => `<option value="${escapeHtml(x.id)}">${escapeHtml(x.nome)}</option>`).join('');
        cultureSelect.innerHTML = '<option value="">Todas</option>' +
            options.culturas.map(x => `<option value="${escapeHtml(x.id)}">${escapeHtml(x.nome)}</option>`).join('');
        refreshFields();
    }

    async function loadReport() {
        showMessage('Carregando relatório...', true);
        const token = localStorage.getItem('token');
        const params = new URLSearchParams({ relatorio: currentReport, periodo: document.getElementById('filterPeriod').value });
        const filters = {
            propriedadeId: propertySelect.value,
            culturaId: cultureSelect.value,
            talhaoId: fieldSelect.value,
            inicio: document.getElementById('filterStart').value,
            fim: document.getElementById('filterEnd').value
        };
        Object.entries(filters).forEach(([key, value]) => {
            if (value) params.set(key, value);
        });

        try {
            const response = await fetch(`/Reports/Data?${params}`, {
                headers: token ? { Authorization: `Bearer ${token}` } : {}
            });
            if (!response.ok) {
                const problem = await response.json().catch(() => null);
                throw new Error(problem?.detail || `Falha ao carregar o relatório (HTTP ${response.status}).`);
            }
            render(await response.json());
            showMessage('');
        } catch (error) {
            output.innerHTML = '';
            showMessage(error.message || 'Falha ao carregar o relatório.');
        }
    }

    function exportCsv() {
        const tables = [...output.querySelectorAll('table')];
        if (!tables.length) {
            showMessage('Não há dados para exportar.');
            return;
        }

        const csv = tables.map(element => [...element.querySelectorAll('tr')]
            .map(row => [...row.querySelectorAll('th,td')]
                .map(cell => {
                    const value = cell.innerText.trim();
                    const safeValue = /^[\s]*[=+\-@]/.test(value) ? `'${value}` : value;
                    return `"${safeValue.replaceAll('"', '""')}"`;
                })
                .join(';'))
            .join('\r\n'))
            .join('\r\n\r\n');
        const blob = new Blob(['\ufeff', csv], { type: 'text/csv;charset=utf-8' });
        const link = document.createElement('a');
        link.href = URL.createObjectURL(blob);
        link.download = `relatorio-${currentReport}.csv`;
        link.click();
        setTimeout(() => URL.revokeObjectURL(link.href), 0);
    }

    tabs.forEach(tab => tab.addEventListener('click', () => {
        currentReport = tab.dataset.report;
        tabs.forEach(item => item.classList.toggle('active', item === tab));
        loadReport();
    }));
    propertySelect.addEventListener('change', refreshFields);
    document.getElementById('applyFilters').addEventListener('click', loadReport);
    document.getElementById('exportCsv').addEventListener('click', exportCsv);
    document.getElementById('printReport').addEventListener('click', () => window.print());

    loadOptions()
        .then(loadReport)
        .catch(error => showMessage(error.message || 'Não foi possível inicializar os relatórios.'));
});
