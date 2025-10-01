function stampa(){
    fetch("http://localhost:5081/api/biglietti-con-proiezioni")
        .then(response => response.json())
        .then(dati => {
            let corpoTabella = document.getElementById("corpo-tabella");
            corpoTabella.innerHTML = ""; 
            console.log(dati);
            
            for (let i = 0; i < dati.length; i++) {
                let b = dati[i];
                corpoTabella.innerHTML += `
                    <tr id="biglietto-${b.bigliettoId}">
                        <td><img src="${b.proiezioneLocandina}" width="100"></td>
                        <td>${b.proiezioneTitolo}</td>
                        <td>${b.proiezioneOrario}</td>
                        <td>${b.proiezioneSala}</td>
                        <td>${b.posto}</td>
                        <td>${b.dataOraAcquisto}</td>
                        <td>${b.costo}</td>
                        <td><button type="button" onclick="elimina(${b.bigliettoId})" class="btn btn-danger">🗑️</button></td>
                    </tr>
                `;
            }
        })
        .catch(error => {
            console.error("Errore: ", error);
        });
}

function elimina(id) {
    fetch(`http://localhost:5081/api/biglietti-con-proiezioni/${id}`, {
        method: 'DELETE',
        mode: 'cors', 
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json' 
        }
    })
    .then(response => {
        if (response.ok) {
            const riga = document.getElementById(`biglietto-${id}`);
            if (riga) {
                riga.remove();
            } else {
                console.error("Riga non trovata:", `biglietto-${id}`);
            }
        }
    })
    .catch(error => {
        console.error("Errore: ", error);
    });
}

stampa();