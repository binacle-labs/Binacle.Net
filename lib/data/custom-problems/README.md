# custom-problems

Generated from `shared/data/custom-problems/` by `just regen lib-data`. Do not edit by hand: edit the source and
run it again.

There is one file here for each source file, with the same name. Each entry is the whole scenario (`Name`, `Bin`,
`Metrics`) plus `Results` and `Items`. Each `Results` value is what one algorithm returned:
`"<packing status> <fill> <fitting status> <fill>"`. A status may carry an early-exit reason as `EarlyExit-<Reason>`.

Embedded by `Binacle.Lib.Data`, read by the lib unit tests only. Every version of an algorithm is tested against
that algorithm's one result here.
