const utils = {
    colors: [
        "#4c854c",
        "#c19c00",
        "#004e8c",
        "#750b1c",
        "#b146c2",
        "#0027b4",
        "#fde300",
        "#5c2e91",
        "#ff8c00",
        "#0b6a0b",
        "#bf0077",
        "#0078d4",
        "#7160e8",
        "#da3b01",
        "#881798",
        "#c50f1f",
        "#00cc6a",
        "#d16164",
        "#7a7574",
        "#e43ba6",
        "#00b7c3",
        "#8e562e",
        "#77004d",
        "#4f6bed"
    ],
    getOrFallback(func, fallbackValue) {
        try {
            var value = func();
            return (value === null || value === undefined) ? fallbackValue : value;
        } catch (e) {
            return fallbackValue;
        }
    },
    saveAuthData(data) {
        this.saveData("auth_data", data, localStorage);
    },
    getAuthData() {
        return this.getData("auth_data", localStorage);
    },
    saveUserDataOnCache(data) {
        return this.saveData("user_cache_info", data, localStorage);
    },
    getUserDataFromCache() {
        return this.getData("user_cache_info", localStorage);
    },
    saveData(key, data, storage) {
        const value = JSON.stringify(data);
        storage.setItem(key, value);
    },
    getData(key, storage) {
        let value = storage.getItem(key);
        const data = JSON.parse(value);
        return data;
    },
    orderStatusMap: {
        'Created': 'Criada',
        'Confirmed': 'Confirmada',
        'AwaitingPickup': 'Aguardando coleta',
        'PickedUp': 'Coletado',
        'AtWarehouse': 'No galpão',
        'InTransitToCustomer': 'Em rota de entrega',
        'Delivered': 'Entregue',
        'Canceled': 'Cancelada',
        'DeliveryFailed': 'Falha na entrega'
    },
    orderStatusColorMap: {
        Created: 'var(--colorPaletteRoyalBlueBorderActive)',
        Confirmed: 'var(--colorPaletteTealBorderActive)',
        AwaitingPickup: 'var(--colorPaletteNavyBorderActive)',
        PickedUp: 'var(--colorPaletteCornflowerBorderActive)',
        AtWarehouse: 'var(--colorPalettePurpleBorderActive)',
        InTransitToCustomer: 'var(--colorPalettePeachBorderActive)',
        Delivered: 'var(--colorPaletteDarkGreenBorderActive)',
        Canceled: 'var(--colorNeutralForeground3)',
        DeliveryFailed: 'var(--colorStatusDangerBorderActive)'
    },
    orderTypeMap: {
        'Standard': "Padrão",
        'Express': "Expressa"
    },
    paymentOrderTypes: {
        'Money': 'Dinheiro',
        'Credit': 'Cartão de crédito',
        'Debit': 'Cartão de débito',
        'Pix': 'Pix'
    },
    userTypeMap: {
        'Root': 'Root',
        'Admin': "Administrador",
        'Courier': "Entregador",
        'Operator': "Atendente",
        'Merchant': "Lojista"
    },
    userStatusMap: {
        Inactive: 'Inativo',
        Active: 'Ativo',
        Blocked: 'Bloqueado',
        WaitingActivation: 'Aguardando Ativação'
    },
    userStatusColorMap: {
        Inactive: 'var(--colorNeutralForeground3)',
        Active: 'var(--colorPaletteDarkGreenBorderActive)',
        Blocked: 'var(--colorStatusDangerBorderActive)',
        WaitingActivation: 'var(--colorPaletteRoyalBlueBorderActive)'
    },
    deliveryWindowStatusMap: {
        Created: "Criada",
        InProgress: "Em progresso",
        Completed: "Finalizada"
    },
    contractStatusMap: {
        Active: 'Ativo',
        Inactive: 'Inativo'
    },
    deliveryWindowStatusColorMap: {
        Created: 'var(--colorPaletteRoyalBlueBorderActive)',
        InProgress: 'var(--colorPalettePeachBorderActive)',
        Completed: 'var(--colorPaletteDarkGreenBorderActive)'
    },
    shipmentTypeMap: {
        'Pickup': 'Coleta',
        'Delivery': 'Entrega',
    },
    shipmentTypeColorMap: {
        Pickup: 'var(--colorPaletteRoyalBlueBorderActive)',
        Delivery: 'var(--colorPalettePeachBorderActive)',
    },
    shipmentStatusMap: {
        Awaiting: 'Aguardando',
        InProgress: 'Em progresso',
        Completed: 'Concluído',
        Canceled: 'Cancelado',
        Failed: 'Falhou'
    },
    shipmentStatusColorMap: {
        Awaiting: 'var(--colorPaletteRoyalBlueBorderActive)',
        InProgress: 'var(--colorPalettePeachBorderActive)',
        Completed: 'var(--colorPaletteDarkGreenBorderActive)',
        Canceled: 'var(--colorNeutralForeground3)',
        Failed: 'var(--colorStatusDangerBorderActive)'
    },
    formatDateOnly(date, fallbackValue) {
        const d = new Date(date);

        if (isNaN(d.getTime())) {
            return fallbackValue;
        }

        const currentDate = new Date();

        const options = {
            day: "numeric",
            month: 'numeric',
            year: 'numeric'
        };
        const result = d.toLocaleDateString('pt-br', options);
        return result;
    },
    formatDate(date, fallbackValue) {
        const d = new Date(date);

        if (isNaN(d.getTime())) {
            return fallbackValue;
        }

        const currentDate = new Date();

        const options = {
            day: "numeric",
            hour: "numeric",
            month: 'long',
            minute: "numeric",
            second: "numeric"
        };


        if (d.getFullYear() !== currentDate.getFullYear()) {
            options.year = 'numeric';
        }

        const result = d.toLocaleDateString('pt-br', options);
        return result;
    },
    formatTimeSpan(inputDate, referenceDate) {
        if (!inputDate)
            return null;
        const diff = utils.calculateDateDifference(inputDate, referenceDate ?? new Date());
        if (diff.totalSeconds < 0) {
            diff.totalSeconds *= -1;
            diff.totalMinutes *= -1;
            diff.totalHours *= -1;
            diff.totalDays *= -1;
        }
        if (diff.totalMinutes < 1) {
            return "menos de 1 minuto";
        }
        else if (diff.totalHours < 1) {
            const minutes = Math.round(diff.totalMinutes);
            return `${minutes} ${minutes === 1 ? 'minuto' : 'minutos'}`;
        }
        else if (diff.totalDays < 1) {
            const hours = Math.round(diff.totalHours);
            return `${hours} ${hours === 1 ? 'hora' : 'horas'}`;
        }
        else if (diff.totalDays < 365) {
            const days = Math.round(diff.totalDays);
            return `${days} ${days === 1 ? 'dia' : 'dias'}`;
        }
        else {
            const years = Math.floor(diff.totalDays / 365);
            const remainingDays = Math.round(diff.totalDays % 365);
            return `${years} ${years === 1 ? 'ano' : 'anos'} e ${remainingDays} ${remainingDays === 1 ? 'dia' : 'dias'}`;
        }
    },
    calculateDateDifference(date1, date2) {
        var startDate = new Date(date1);
        var endDate = new Date(date2);

        var differenceInMilliseconds = endDate - startDate;

        var totalDays = differenceInMilliseconds / (1000 * 60 * 60 * 24);
        var totalHours = differenceInMilliseconds / (1000 * 60 * 60);
        var totalMinutes = differenceInMilliseconds / (1000 * 60);
        var totalSeconds = differenceInMilliseconds / 1000;

        var seconds = Math.floor(differenceInMilliseconds / 1000) % 60;
        var minutes = Math.floor(differenceInMilliseconds / (1000 * 60)) % 60;
        var hours = Math.floor(differenceInMilliseconds / (1000 * 60 * 60)) % 24;
        var days = Math.floor(differenceInMilliseconds / (1000 * 60 * 60 * 24));

        return {
            seconds,
            minutes,
            hours,
            days,
            totalDays,
            totalHours,
            totalMinutes,
            totalSeconds
        };
    },
    formatCurrency(value) {
        const numericValue = parseFloat(value);
        if (!isNaN(numericValue)) {
            const formattedValue = numericValue.toLocaleString('pt-BR', {
                style: 'currency',
                currency: 'BRL',
            });

            return formattedValue;
        }
    },
    formatAddress(address, separator) {
        if (!address) return "";
        if (!separator)
            separator = "\n";
        let lines = [];
        let firstLine = [address.street, address.number, address.complement].filter(x => x).join(", ");
        if (firstLine) lines.push(firstLine);
        if (address.district) lines.push(address.district);
        let lastLine = [address.postalCode, address.city, address.state].filter(x => x).join(" ");
        if (lastLine) lines.push(lastLine);
        return lines.join(separator);
    },
    formatCpf(cpf) {
        if (cpf === null || cpf === undefined) {
            return null;
        }
        cpf = cpf.toString().replace(/\D/g, '');
        cpf = cpf.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4');
        return cpf;
    },
    formatCnpj(cnpj) {
        if (cnpj === null || cnpj === undefined) {
            return null;
        }
        cnpj = cnpj.toString().replace(/\D/g, '');
        cnpj = cnpj.replace(/^(\d{2})(\d)/, '$1.$2');
        cnpj = cnpj.replace(/^(\d{2})\.(\d{3})(\d)/, '$1.$2.$3');
        cnpj = cnpj.replace(/\.(\d{3})(\d)/, '.$1/$2');
        cnpj = cnpj.replace(/(\d{4})(\d)/, '$1-$2');
        return cnpj;
    },
    formatPhoneNumber(phoneNumber) {
        if (phoneNumber === null || phoneNumber === undefined) {
            return null;
        }

        phoneNumber = phoneNumber.toString().replace(/\D/g, '');

        if (phoneNumber.startsWith('55')) {
            phoneNumber = phoneNumber.slice(2);
        }

        if (phoneNumber.length === 11) {
            phoneNumber = phoneNumber.replace(/(\d{2})(\d{5})(\d{4})/, '($1) $2-$3');
        } else if (phoneNumber.length === 10) {
            phoneNumber = phoneNumber.replace(/(\d{2})(\d{4})(\d{4})/, '($1) $2-$3');
        } else {
            return phoneNumber;
        }

        return phoneNumber;
    },
    isDarkMode() {
        switch (this.getData("theme", localStorage)) {
            case "light":
                return false;
            case "dark":
                return true;
            default:
                return window.matchMedia("(prefers-color-scheme: dark)").matches;
        }
    },
    isNullOrWhitespace(input) {
        return !input || !input.trim();
    },
    getLetterByIndex(number) {
        let letters = ["A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"];
        let index = number % 26;
        let extra = Math.floor(number / 26);
        if (extra > 0) {
            return letters[index] + extra;
        } else {
            return letters[index];
        }
    },
    range(n) { return Array.from({ length: n }, (_, i) => i) },
    zip(...arrays) {
        const length = Math.min(...arrays.map(arr => arr.length));
        return Array.from({ length }, (_, i) => arrays.map(arr => arr[i]));
    },
    trucante(str, len) {
        return str.slice?.(0, len) + (str.length > len ? "..." : "")
    },
    getColorById(id) {
        if (id === null || id === undefined) {
            return "#000000"; // Default color if id is null or undefined
        }
        const positiveId = Math.abs(id);
        const index = positiveId % utils.colors.length;
        return utils.colors[index];
    },
    groupBy(array, keySelector) {
        const map = array.reduce((groups, item) => {
            const key = keySelector(item);
            if (!groups[key]) {
                groups[key] = [];
            }
            groups[key].push(item);
            return groups;
        }, {});

        return Object.entries(map).map(([key, items]) => ({
            key,
            items
        }));
    },
    // Function to determine if a color is light or dark, the input is a hex color string
    isLightColor(hex) {
        if (!/^#([0-9A-F]{3}){1,2}$/i.test(hex)) {
            return hex;
        }

        // Remove the hash at the start if it's there
        hex = hex.replace(/^#/, '');

        // Convert 3-digit hex to 6-digit hex
        if (hex.length === 3) {
            hex = hex.split('').map(x => x + x).join('');
        }

        // Parse the r, g, b values
        const r = parseInt(hex.slice(0, 2), 16);
        const g = parseInt(hex.slice(2, 4), 16);
        const b = parseInt(hex.slice(4, 6), 16);

        // Calculate the luminance
        const luminance = (0.299 * r + 0.587 * g + 0.114 * b) / 255;

        return luminance > 0.5;
    },
    getColorContrast(hex) {
        if (!this.isLightColor(hex)) {
            return "#FFFFFF"; // Return white for dark colors
        }
        return "#000000"; // Return black for light colors
    }
}

export default utils;