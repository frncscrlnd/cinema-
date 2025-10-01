function stampa() {
    fetch("http://localhost:5081/api/proiezioni")
        .then(response => response.json())
        .then(dati => {
            let corpoTabella = document.getElementById("corpo-tabella");
            corpoTabella.innerHTML = ""; 
            console.log(dati);

            dati.sort((a, b) => {
                const dataA = new Date(a.dataOraProiezione);
                const dataB = new Date(b.dataOraProiezione);
                
                return dataA - dataB;
            });

            for (let [indice, p] of dati.entries()) {
                corpoTabella.innerHTML += `
                    <tr id="biglietto-${p.id}">
                        <td><img src="${p.locandina}" width="100"></td>
                        <td>${p.titolo}</td>
                        <td>${p.genere}</td>
                        <td>${p.descrizione}</td>
                        <td>${p.lingua}</td>
                        <td>${p.dataOraProiezione}</td>
                        <td>${p.sala}</td>
                        <td class="bottoni-verticali">
                            <button type="button" onclick="acquista(${p.id})" class="btn btn-warning">Acquista</button>
                            <button class="btn btn-primary btn-sm modifica-btn" id="${p.id}">Modifica</button>
                        </td>
                    </tr>
                `;
            }

            document.querySelectorAll('.modifica-btn').forEach(btn => {
                btn.addEventListener('click', function() {
                    const id = this.getAttribute('id');
                    window.location.href = `../modificaProiezione/modificaProiezione.html?id=${id}`;
                });
            });
        })
        .catch(err => {
            console.error("Errore: ", err);
        });
}

stampa();

function acquista(proiezioneId) {
    window.location.href = `../aggiuntaBiglietto/aggiuntaBiglietto.html?proiezioneId=${proiezioneId}`;
}