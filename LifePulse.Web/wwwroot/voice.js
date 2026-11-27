window.lifePulseAudio = {
    recorder: null,
    chunks: [],
    start: async function () {
        const stream = await navigator.mediaDevices.getUserMedia({ audio: true });
        this.chunks = [];
        this.recorder = new MediaRecorder(stream);
        this.recorder.ondataavailable = e => this.chunks.push(e.data);
        this.recorder.start();
    },
    stop: function () {
        return new Promise(resolve => {
            if (!this.recorder) { resolve(""); return; }
            this.recorder.onstop = () => {
                const blob = new Blob(this.chunks, { type: 'audio/webm' });
                const reader = new FileReader();
                reader.onloadend = () => resolve(reader.result);
                reader.readAsDataURL(blob);
                this.recorder.stream.getTracks().forEach(t => t.stop());
            };
            this.recorder.stop();
        });
    }
};
