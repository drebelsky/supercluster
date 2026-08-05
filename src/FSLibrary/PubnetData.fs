// Copyright 2024 Stellar Development Foundation and contributors. Licensed
// under the Apache License, Version 2.0. See the COPYING file at the root
// of this distribution or at http://www.apache.org/licenses/LICENSE-2.0

module PubnetData


// This module provides a set of distributions observed from pubnet. We last
// updated the distributions in October 2024. The apply duration and weight
// distributions are from replaying 5000 recent pubnet ledgers. The other
// distributions contain 3 months of soroban data starting from 6/24/24.
// The soroban distributions re represented as a list of (value, weight) pairs,
// where the weight is in parts-per-thousand.
//
// The intention is to use these distributions to enable testing of core under
// real-world conditions, with a particular focus on overlay performance. Given
// that the overlay is the primary focus, we've trimmed the tails of the
// instructions, read/write bytes, and data entries distributions as these tend
// to overload the relative low CPU counts we're able to allocate in
// supercluster. Instead, we make up for the impact of more cpu-intensive
// transactions by modeling apply-time using the apply duration and weight
// distributions. We do not trim the transaction size or wasm size distributions
// so that the overlay remains realistically stressed.

// Use the `HistogramGenerator.py` script in the `scripts` directory of the
// `stellar-core` repo to generate histograms from Hubble data.

let pubnetApplyDuration =
    seq {
        20
        38
        97
        425
        990
    }


let pubnetApplyWeight =
    seq {
        25
        50
        20
        4
        1
    }

// NOTE: This distribution has been trimmed. See module-level comment for more
// info.
let pubnetInstructions =
    [ (2151881, 929)
      (6098743, 48)
      (10045606, 7)
      (13992468, 7)
      (17939330, 3)
      (21886193, 3)
      (25833055, 1)
      (29779917, 1) ]

// NOTE: This distribution has been trimmed. See module-level comment for more
// info.
let pubnetTotalKiloBytes = [ (1, 763); (2, 222); (3, 1); (4, 9); (6, 1); (7, 1); (8, 1); (13, 1); (28, 1) ]

let pubnetTxSizeBytes = [ (947, 941); (2257, 51); (3566, 7); (4876, 1) ]

// Temporary default until the next time distributions are updated: 0 means we
// won't add any additional padding
let pubnetByteCounts =
    [ (803, 950)
      (2081, 30)
      (3359, 1)
      (4636, 2)
      (5914, 7)
      (7192, 1)
      (9748, 2)
      (13581, 4)
      (14859, 2)
      (16137, 1) ]

let pubnetWasmBytes =
    [ (6972, 568)
      (17760, 200)
      (28549, 65)
      (39337, 19)
      (50126, 58)
      (60914, 6)
      (93279, 19)
      (104067, 19)
      (114856, 13)
      (125644, 32) ]


// NOTE: This distribution has been trimmed. See module-level comment for more
// info.
// Also note that the data entries distribution is skewed so that in most cases
// cases there are more kilobytes of I/O than data entries. This is to avoid a
// problem in which loadgen rounds the size of each data entry up (from 0kb to
// 1kb) and underestimates the resources required for the write. This will be
// fixed as part of stellar-core issue #4231.
let pubnetDataEntries =
    [ (0, 85)
      (1, 69)
      (2, 2)
      (3, 639)
      (4, 82)
      (5, 117)
      (6, 1)
      (7, 2)
      (10, 1)
      (11, 2) ]

let pubnetPayWeight = 85
let pubnetInvokeWeight = 15
let pubnetUploadWeight = 0
