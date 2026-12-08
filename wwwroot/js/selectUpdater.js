/**
 * Actualiza el select esclavo según el valor del select master y las listas indicadas
 * Se comprueba que los valores seán válidos.
 * Los valores del select master deben ser integers de 0 a longitud-1
 * El select esclavo no tiene value aparte del textContent
 * 
 * @param {string} masterSelectName
 * @param {string} slaveSelectName
 * @param {string[][]} slaveLists
 * @param {string} noMasterPlaceholdder
 * @param {string} slavePlaceholder
 */
function updateSlaveSelect (masterSelectName, slaveSelectName, slaveLists, noMasterPlaceholdder, slavePlaceholder) {

    const masterSelect = document.querySelector(`select[name="${masterSelectName}"]`);
    const slaveSelect = document.querySelector(`select[name="${slaveSelectName}"]`);

    if (masterSelect && slaveSelect) {

        const masterValue = masterSelect.value;

        slaveSelect.innerHTML = '';

        const placeholderOption = document.createElement('option');
        placeholderOption.value = '';
        placeholderOption.textContent = masterValue in slaveLists
            ? slavePlaceholder
            : noMasterPlaceholdder;
        
        slaveSelect.appendChild(placeholderOption);

        slaveLists[masterValue]?.forEach(slaveItem =>{
            const slaveOption = document.createElement('option');
            slaveOption.textContent = slaveItem;

            slaveSelect.appendChild(slaveOption);
        });

    }

}
