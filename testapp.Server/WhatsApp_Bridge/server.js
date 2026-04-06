const { Client, LocalAuth } = require('whatsapp-web.js');
const qrcode = require('qrcode-terminal');
const express = require('express');
const fs = require('fs');

const app = express();
app.use(express.json());

// --- 1. DEFINE THE API ROUTES FIRST ---
app.post('/send-whatsapp', async (req, res) => {
    let { number, message } = req.body;
    console.log(`📩 Request received for: ${number}`);

    try {
        let chatId;

        // UPDATED: Check for both @g.us (Groups) and @lid (New WhatsApp Identities)
        if (number.includes('@g.us') || number.includes('@lid')) {
            chatId = number;
        } else {
            let cleanedNumber = number.replace(/\D/g, '');
            if (cleanedNumber.startsWith('0')) {
                cleanedNumber = '92' + cleanedNumber.substring(1);
            }
            chatId = `${cleanedNumber}@c.us`;
        }

        await client.sendMessage(chatId, message);
        console.log(`✅ Message sent to: ${chatId}`);
        res.status(200).json({ status: 'Success' });
    } catch (err) {
        console.error('❌ WhatsApp Send Error:', err.message);
        res.status(500).json({ error: err.message });
    }
});
// --- 2. SETUP WHATSAPP CLIENT ---
let edgePath = 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe';
if (!fs.existsSync(edgePath)) {
    edgePath = 'C:\\Program Files\\Microsoft\\Edge\\Application\\msedge.exe';
}

const client = new Client({
    authStrategy: new LocalAuth(),
    puppeteer: {
        executablePath: edgePath,
        args: ['--no-sandbox'],
        headless: true // Keep false to see the Edge window
    }
});

client.on('qr', (qr) => {
    console.log('📲 QR RECEIVED:');
    qrcode.generate(qr, { small: true });
});

client.on('ready', () => console.log('✅ READY! WhatsApp Bridge is Online.'));

//--------------- Group ID in console ---------------------------
//client.on('message_create', async (msg) => {
//    if (msg.body === '!getid') {
//        // This will show you exactly where the message was sent TO
//        console.log("----------------------------");
//        console.log("Group ID (JID):", msg.to);
//        console.log("----------------------------");
//    }
//});

// --- 3. START EVERYTHING ---
console.log("⏳ Initializing...");
client.initialize();

app.listen(3000, () => {
    console.log('🌐 Server running on http://localhost:3000');
    console.log('🚀 Route ready: POST /send-whatsapp');
});