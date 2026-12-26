// SPDX-License-Identifier: MIT OR Apache-2.0
import { existsSync, readFileSync, readdirSync, watch, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { initWasm, Resvg } from '@resvg/resvg-wasm';

const root = dirname(fileURLToPath(import.meta.url));
const source = join(root, 'src');
const icons = join(root, '../Packages/com.vrclearn.vrcicons/Icons');
const check = process.argv.includes('--check');
await initWasm(readFileSync(fileURLToPath(import.meta.resolve('@resvg/resvg-wasm/index_bg.wasm'))));

function files(dir, extension) {
    return readdirSync(dir, { recursive: true }).filter(path => path.endsWith(extension)).sort();
}

function render(path) {
    const svg = new Resvg(readFileSync(path));
    try {
        const image = svg.render();
        try {
            if (image.width !== 64 || image.height !== 64) throw new Error('Expected 64x64: ' + path);
            return Buffer.from(image.asPng());
        } finally {
            image.free();
        }
    } finally {
        svg.free();
    }
}

function build() {
    const pending = new Set(files(icons, '.png'));
    const sources = files(source, '.svg');
    for (const path of sources) {
        const name = path.replace(/\.svg$/, '.png');
        pending.delete(name);
        const target = join(icons, name);
        const png = render(join(source, path));
        if (existsSync(target) && png.equals(readFileSync(target))) continue;
        if (check) {
            console.error('Missing or stale PNG:', name);
            process.exitCode = 1;
        } else {
            writeFileSync(target, png);
            console.log('Exported', name);
        }
    }
    for (const path of pending) {
        console.error('Missing SVG source for', path);
        process.exitCode = 1;
    }
    console.log('Processed', sources.length, 'SVG icons.');
}

if (process.argv.includes('--watch')) {
    let timer;
    watch(source, { recursive: true }, (_, path) => {
        if (path && !path.endsWith('.svg')) return;
        clearTimeout(timer);
        timer = setTimeout(() => {
            try {
                build();
            } catch (error) {
                console.error(error);
            }
        }, 120);
    });
}
build();
