function stampa(id) {
    fetch(`http://localhost:5081/api/biglietti-con-proiezioni/${id}`)
        .then(response => {
            if (!response.ok) {
                if (response.status === 404) {
                    throw new Error("Biglietto non trovato.");
                } else {
                    throw new Error("Errore nel recupero del biglietto.");
                }
            }
            return response.json();
        })
        .then(result => {
            const b = result; 

            const biglietto = document.querySelector(".biglietto");

            const dati = `
                <div class="codice">Codice: ${b.uuid}</div>
                <div class="titolo">Titolo: ${b.proiezioneTitolo}</div>
                <div class="dataOra">Data e ora: ${new Date(b.proiezioneOrario).toLocaleString('it-IT')}</div>
                <div class="sala">Sala: ${b.proiezioneSala}</div>
                <div class="posto">Posto: ${b.posto}</div>
                <div class="dataOraAcquisto">Acquistato il: ${new Date(b.dataOraAcquisto).toLocaleString('it-IT')}</div>
                <div class="prezzo">Prezzo: ${Number(b.costo).toFixed(2)} €</div>
            `;

            biglietto.innerHTML = dati;
        })
}
const urlParams = new URLSearchParams(window.location.search);
const bigliettoId = urlParams.get('id');
stampa(bigliettoId);
